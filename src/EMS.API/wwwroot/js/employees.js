if (!requireAuth()) throw new Error('Not authenticated');

const user = getUser();
const isAdmin = user.role === 'Admin';

document.getElementById('sidebar-username').textContent = user.username || '—';
document.getElementById('sidebar-role').textContent = user.role || '—';

if (isAdmin) document.getElementById('btn-add-emp').style.display = '';

document.getElementById('logout-btn').addEventListener('click', () => {
  clearAuth();
  window.location.href = '/index.html';
});

// State
let currentPage = 1;
let currentPageSize = 10;
let searchTimer = null;
let deleteEmpId = null;

const empModal = new bootstrap.Modal(document.getElementById('empModal'));
const viewModal = new bootstrap.Modal(document.getElementById('viewModal'));
const deleteModal = new bootstrap.Modal(document.getElementById('deleteModal'));

// Load departments for filter
async function loadDepartments() {
  const res = await apiFetch('/employees/departments');
  if (!res || !res.ok) return;
  const depts = await res.json();
  const sel = document.getElementById('dept-filter');
  depts.forEach(d => {
    const opt = document.createElement('option');
    opt.value = d;
    opt.textContent = d;
    sel.appendChild(opt);
  });
}

// Load employees table
async function loadEmployees() {
  const search = document.getElementById('search-input').value.trim();
  const dept = document.getElementById('dept-filter').value;
  const status = document.getElementById('status-filter').value;

  const params = new URLSearchParams({
    page: currentPage,
    pageSize: currentPageSize
  });
  if (search) params.set('search', search);
  if (dept) params.set('department', dept);
  if (status !== '') params.set('isActive', status);

  setLoading(true);
  try {
    const res = await apiFetch(`/employees?${params}`);
    if (!res || !res.ok) { showToast('Failed to load employees.', 'danger'); return; }
    const data = await res.json();
    renderTable(data);
  } catch {
    showToast('Error loading employees.', 'danger');
  } finally {
    setLoading(false);
  }
}

function renderTable(data) {
  const tbody = document.getElementById('emp-tbody');
  const total = data.totalCount;
  const from = total === 0 ? 0 : (currentPage - 1) * currentPageSize + 1;
  const to = Math.min(currentPage * currentPageSize, total);

  document.getElementById('result-info').textContent = total === 0 ? 'No employees found' : `Showing ${from}–${to} of ${total}`;

  if (!data.data || data.data.length === 0) {
    tbody.innerHTML = '<tr><td colspan="7" class="text-center py-5 text-muted">No employees found.</td></tr>';
    document.getElementById('pagination').innerHTML = '';
    document.getElementById('pagination-info').textContent = '';
    return;
  }

  tbody.innerHTML = data.data.map(emp => `
    <tr>
      <td>
        <div class="d-flex align-items-center gap-2">
          <div class="avatar">${getInitials(emp.firstName, emp.lastName)}</div>
          <div>
            <div class="fw-semibold">${emp.firstName} ${emp.lastName}</div>
            <div class="text-muted small">${emp.email}</div>
          </div>
        </div>
      </td>
      <td><code>${emp.employeeCode}</code></td>
      <td>${emp.department}</td>
      <td>${emp.designation}</td>
      <td>${formatDate(emp.joiningDate)}</td>
      <td>
        <span class="badge ${emp.isActive ? 'badge-active' : 'badge-inactive'}">
          ${emp.isActive ? 'Active' : 'Inactive'}
        </span>
      </td>
      <td class="text-end">
        <button class="btn btn-sm btn-outline-info me-1" onclick="viewEmployee(${emp.employeeId})" title="View">👁</button>
        ${isAdmin ? `
          <button class="btn btn-sm btn-outline-primary me-1" onclick="editEmployee(${emp.employeeId})" title="Edit">✏️</button>
          <button class="btn btn-sm btn-outline-danger" onclick="confirmDelete(${emp.employeeId}, '${emp.firstName} ${emp.lastName}')" title="Delete">🗑</button>
        ` : ''}
      </td>
    </tr>
  `).join('');

  renderPagination(data.totalPages, data.page);
  document.getElementById('pagination-info').textContent = `Page ${data.page} of ${data.totalPages}`;
}

function renderPagination(totalPages, currentPageNum) {
  const ul = document.getElementById('pagination');
  if (totalPages <= 1) { ul.innerHTML = ''; return; }

  let html = `<li class="page-item ${currentPageNum === 1 ? 'disabled' : ''}">
    <a class="page-link" href="#" onclick="goToPage(${currentPageNum - 1})">‹</a></li>`;

  const start = Math.max(1, currentPageNum - 2);
  const end = Math.min(totalPages, currentPageNum + 2);
  if (start > 1) html += `<li class="page-item"><a class="page-link" href="#" onclick="goToPage(1)">1</a></li><li class="page-item disabled"><span class="page-link">…</span></li>`;

  for (let i = start; i <= end; i++) {
    html += `<li class="page-item ${i === currentPageNum ? 'active' : ''}">
      <a class="page-link" href="#" onclick="goToPage(${i})">${i}</a></li>`;
  }

  if (end < totalPages) html += `<li class="page-item disabled"><span class="page-link">…</span></li><li class="page-item"><a class="page-link" href="#" onclick="goToPage(${totalPages})">${totalPages}</a></li>`;

  html += `<li class="page-item ${currentPageNum === totalPages ? 'disabled' : ''}">
    <a class="page-link" href="#" onclick="goToPage(${currentPageNum + 1})">›</a></li>`;

  ul.innerHTML = html;
}

function goToPage(page) {
  event.preventDefault();
  currentPage = page;
  loadEmployees();
}

// View Employee
async function viewEmployee(id) {
  setLoading(true);
  try {
    const res = await apiFetch(`/employees/${id}`);
    if (!res || !res.ok) { showToast('Employee not found.', 'danger'); return; }
    const emp = await res.json();

    document.getElementById('view-modal-body').innerHTML = `
      <div class="text-center mb-4">
        <div class="avatar mx-auto mb-3" style="width:64px;height:64px;font-size:1.5rem;">
          ${getInitials(emp.firstName, emp.lastName)}
        </div>
        <h5 class="mb-0 fw-bold">${emp.firstName} ${emp.lastName}</h5>
        <p class="text-muted mb-1">${emp.designation} · ${emp.department}</p>
        <span class="badge ${emp.isActive ? 'badge-active' : 'badge-inactive'}">
          ${emp.isActive ? 'Active' : 'Inactive'}
        </span>
      </div>
      <div class="row g-3">
        <div class="col-md-6">
          <label class="text-muted small">Employee Code</label>
          <p class="fw-semibold"><code>${emp.employeeCode}</code></p>
        </div>
        <div class="col-md-6">
          <label class="text-muted small">Email</label>
          <p class="fw-semibold">${emp.email}</p>
        </div>
        <div class="col-md-6">
          <label class="text-muted small">Department</label>
          <p class="fw-semibold">${emp.department}</p>
        </div>
        <div class="col-md-6">
          <label class="text-muted small">Designation</label>
          <p class="fw-semibold">${emp.designation}</p>
        </div>
        <div class="col-md-6">
          <label class="text-muted small">Joining Date</label>
          <p class="fw-semibold">${formatDate(emp.joiningDate)}</p>
        </div>
        <div class="col-md-6">
          <label class="text-muted small">Status</label>
          <p class="fw-semibold">${emp.isActive ? 'Active' : 'Inactive'}</p>
        </div>
        <hr>
        <div class="col-md-6">
          <label class="text-muted small">Created By</label>
          <p class="fw-semibold">${emp.createdBy || '—'}</p>
        </div>
        <div class="col-md-6">
          <label class="text-muted small">Created On</label>
          <p class="fw-semibold">${formatDateTime(emp.createdOn)}</p>
        </div>
        <div class="col-md-6">
          <label class="text-muted small">Modified By</label>
          <p class="fw-semibold">${emp.modifiedBy || '—'}</p>
        </div>
        <div class="col-md-6">
          <label class="text-muted small">Modified On</label>
          <p class="fw-semibold">${formatDateTime(emp.modifiedOn)}</p>
        </div>
      </div>`;

    viewModal.show();
  } catch {
    showToast('Error loading employee details.', 'danger');
  } finally {
    setLoading(false);
  }
}

// Add Employee
document.getElementById('btn-add-emp').addEventListener('click', () => {
  document.getElementById('modal-title').textContent = 'Add Employee';
  document.getElementById('emp-form').reset();
  document.getElementById('emp-form').classList.remove('was-validated');
  document.getElementById('emp-id').value = '';
  document.getElementById('emp-code').disabled = false;
  empModal.show();
});

// Edit Employee
async function editEmployee(id) {
  setLoading(true);
  try {
    const res = await apiFetch(`/employees/${id}`);
    if (!res || !res.ok) { showToast('Employee not found.', 'danger'); return; }
    const emp = await res.json();

    document.getElementById('modal-title').textContent = 'Edit Employee';
    document.getElementById('emp-form').classList.remove('was-validated');
    document.getElementById('emp-id').value = emp.employeeId;
    document.getElementById('emp-code').value = emp.employeeCode;
    document.getElementById('emp-code').disabled = true;
    document.getElementById('emp-first-name').value = emp.firstName;
    document.getElementById('emp-last-name').value = emp.lastName;
    document.getElementById('emp-email').value = emp.email;
    document.getElementById('emp-department').value = emp.department;
    document.getElementById('emp-designation').value = emp.designation;
    document.getElementById('emp-joining-date').value = emp.joiningDate.split('T')[0];
    document.getElementById('emp-status').value = emp.isActive.toString();

    empModal.show();
  } catch {
    showToast('Error loading employee.', 'danger');
  } finally {
    setLoading(false);
  }
}

// Save Employee (Create or Update)
document.getElementById('btn-save-emp').addEventListener('click', async () => {
  const form = document.getElementById('emp-form');
  form.classList.add('was-validated');
  if (!form.checkValidity()) return;

  const id = document.getElementById('emp-id').value;
  const isEdit = !!id;
  const spinner = document.getElementById('save-spinner');
  const btn = document.getElementById('btn-save-emp');
  btn.disabled = true;
  spinner.classList.remove('d-none');

  const payload = {
    firstName: document.getElementById('emp-first-name').value.trim(),
    lastName: document.getElementById('emp-last-name').value.trim(),
    email: document.getElementById('emp-email').value.trim(),
    department: document.getElementById('emp-department').value.trim(),
    designation: document.getElementById('emp-designation').value.trim(),
    joiningDate: document.getElementById('emp-joining-date').value,
    isActive: document.getElementById('emp-status').value === 'true'
  };

  if (!isEdit) {
    payload.employeeCode = document.getElementById('emp-code').value.trim();
  }

  try {
    const res = await apiFetch(
      isEdit ? `/employees/${id}` : '/employees',
      { method: isEdit ? 'PUT' : 'POST', body: JSON.stringify(payload) }
    );

    if (res && res.ok) {
      empModal.hide();
      showToast(`Employee ${isEdit ? 'updated' : 'created'} successfully!`, 'success');
      currentPage = 1;
      await loadEmployees();
      await loadDepartments();
    } else {
      const err = await res.json();
      showToast(err.message || 'Failed to save employee.', 'danger');
    }
  } catch {
    showToast('Error saving employee.', 'danger');
  } finally {
    btn.disabled = false;
    spinner.classList.add('d-none');
  }
});

// Delete
function confirmDelete(id, name) {
  deleteEmpId = id;
  document.getElementById('delete-emp-name').textContent = name;
  deleteModal.show();
}

document.getElementById('btn-confirm-delete').addEventListener('click', async () => {
  if (!deleteEmpId) return;
  try {
    const res = await apiFetch(`/employees/${deleteEmpId}`, { method: 'DELETE' });
    if (res && res.ok) {
      deleteModal.hide();
      showToast('Employee deleted.', 'success');
      await loadEmployees();
    } else {
      showToast('Failed to delete employee.', 'danger');
    }
  } catch {
    showToast('Error deleting employee.', 'danger');
  } finally {
    deleteEmpId = null;
  }
});

// Search / filter event handlers
document.getElementById('search-input').addEventListener('input', () => {
  clearTimeout(searchTimer);
  searchTimer = setTimeout(() => { currentPage = 1; loadEmployees(); }, 350);
});
document.getElementById('dept-filter').addEventListener('change', () => { currentPage = 1; loadEmployees(); });
document.getElementById('status-filter').addEventListener('change', () => { currentPage = 1; loadEmployees(); });
document.getElementById('page-size').addEventListener('change', (e) => {
  currentPageSize = parseInt(e.target.value);
  currentPage = 1;
  loadEmployees();
});
document.getElementById('btn-clear-filter').addEventListener('click', () => {
  document.getElementById('search-input').value = '';
  document.getElementById('dept-filter').value = '';
  document.getElementById('status-filter').value = '';
  currentPage = 1;
  loadEmployees();
});

// Init
loadDepartments();
loadEmployees();
