using EMS.Application.Common;
using EMS.Application.DTOs;
using EMS.Application.Interfaces;
using EMS.Domain.Entities;
using EMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMS.Infrastructure.Repositories;

public class EmployeeRepository(ApplicationDbContext db) : IEmployeeRepository
{
    public async Task<PagedResult<Employee>> GetAllAsync(EmployeeFilterDto filter)
    {
        var query = db.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var s = filter.Search.ToLower();
            query = query.Where(e =>
                e.FirstName.ToLower().Contains(s) ||
                e.LastName.ToLower().Contains(s) ||
                e.Email.ToLower().Contains(s) ||
                e.EmployeeCode.ToLower().Contains(s) ||
                e.Department.ToLower().Contains(s) ||
                e.Designation.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(filter.Department))
            query = query.Where(e => e.Department == filter.Department);

        if (filter.IsActive.HasValue)
            query = query.Where(e => e.IsActive == filter.IsActive.Value);

        var total = await query.CountAsync();

        var data = await query
            .OrderByDescending(e => e.CreatedOn)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Employee>
        {
            Data = data,
            TotalCount = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public Task<Employee?> GetByIdAsync(int id) =>
        db.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);

    public Task<Employee?> GetByEmailAsync(string email) =>
        db.Employees.FirstOrDefaultAsync(e => e.Email.ToLower() == email.ToLower());

    public Task<Employee?> GetByCodeAsync(string code) =>
        db.Employees.FirstOrDefaultAsync(e => e.EmployeeCode.ToLower() == code.ToLower());

    public async Task<Employee> CreateAsync(Employee employee)
    {
        db.Employees.Add(employee);
        await db.SaveChangesAsync();
        return employee;
    }

    public async Task<Employee> UpdateAsync(Employee employee)
    {
        db.Employees.Update(employee);
        await db.SaveChangesAsync();
        return employee;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var emp = await db.Employees.FindAsync(id);
        if (emp == null) return false;
        db.Employees.Remove(emp);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<DashboardDto> GetDashboardStatsAsync()
    {
        var total = await db.Employees.CountAsync();
        var active = await db.Employees.CountAsync(e => e.IsActive);
        var byDept = await db.Employees
            .GroupBy(e => e.Department)
            .Select(g => new DepartmentCountDto { Department = g.Key, Count = g.Count() })
            .ToListAsync();

        return new DashboardDto
        {
            TotalEmployees = total,
            ActiveEmployees = active,
            InactiveEmployees = total - active,
            ByDepartment = byDept
        };
    }

    public async Task<IEnumerable<string>> GetDepartmentsAsync() =>
        await db.Employees.Select(e => e.Department).Distinct().OrderBy(d => d).ToListAsync();
}
