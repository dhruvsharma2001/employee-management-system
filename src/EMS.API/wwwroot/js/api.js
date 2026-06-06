const API_BASE = '/api';

function getToken() { return localStorage.getItem('ems_token'); }
function getUser() { return JSON.parse(localStorage.getItem('ems_user') || '{}'); }

function authHeaders() {
  return {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${getToken()}`
  };
}

async function apiFetch(url, options = {}) {
  const res = await fetch(`${API_BASE}${url}`, {
    headers: authHeaders(),
    ...options
  });

  if (res.status === 401) {
    clearAuth();
    window.location.href = '/index.html';
    return;
  }

  return res;
}

function clearAuth() {
  localStorage.removeItem('ems_token');
  localStorage.removeItem('ems_user');
}

function isLoggedIn() {
  const token = getToken();
  if (!token) return false;
  try {
    const payload = JSON.parse(atob(token.split('.')[1]));
    return payload.exp * 1000 > Date.now();
  } catch { return false; }
}

function requireAuth() {
  if (!isLoggedIn()) {
    window.location.href = '/index.html';
    return false;
  }
  return true;
}

function requireAdmin() {
  if (!requireAuth()) return false;
  if (getUser().role !== 'Admin') {
    showToast('Access denied. Admin only.', 'danger');
    return false;
  }
  return true;
}

// Toast notifications
function showToast(message, type = 'success') {
  const id = `toast-${Date.now()}`;
  const icons = { success: '✓', danger: '✗', warning: '⚠', info: 'ℹ' };
  const html = `
    <div id="${id}" class="toast align-items-center text-white bg-${type} border-0" role="alert" aria-live="assertive">
      <div class="d-flex">
        <div class="toast-body">${icons[type] || ''} ${message}</div>
        <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
      </div>
    </div>`;
  document.getElementById('toast-container').insertAdjacentHTML('beforeend', html);
  const el = document.getElementById(id);
  const t = new bootstrap.Toast(el, { delay: 3500 });
  t.show();
  el.addEventListener('hidden.bs.toast', () => el.remove());
}

function formatDate(dateStr) {
  if (!dateStr) return '—';
  return new Date(dateStr).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' });
}

function formatDateTime(dateStr) {
  if (!dateStr) return '—';
  return new Date(dateStr).toLocaleString('en-IN', { day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' });
}

function getInitials(first, last) {
  return `${(first || '?')[0]}${(last || '?')[0]}`.toUpperCase();
}

function setLoading(show) {
  document.getElementById('loading-overlay').classList.toggle('show', show);
}
