using EMS.Application.Common;
using EMS.Application.DTOs;
using EMS.Application.Interfaces;
using EMS.Domain.Entities;

namespace EMS.Application.Services;

public class EmployeeService(IEmployeeRepository repo) : IEmployeeService
{
    public async Task<PagedResult<EmployeeDto>> GetAllAsync(EmployeeFilterDto filter)
    {
        var paged = await repo.GetAllAsync(filter);
        return new PagedResult<EmployeeDto>
        {
            Data = paged.Data.Select(MapToDto),
            TotalCount = paged.TotalCount,
            Page = paged.Page,
            PageSize = paged.PageSize
        };
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var emp = await repo.GetByIdAsync(id);
        return emp == null ? null : MapToDto(emp);
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, string createdBy)
    {
        var existing = await repo.GetByEmailAsync(dto.Email);
        if (existing != null)
            throw new InvalidOperationException("An employee with this email already exists.");

        var existingCode = await repo.GetByCodeAsync(dto.EmployeeCode);
        if (existingCode != null)
            throw new InvalidOperationException("An employee with this code already exists.");

        var employee = new Employee
        {
            EmployeeCode = dto.EmployeeCode,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Department = dto.Department,
            Designation = dto.Designation,
            JoiningDate = dto.JoiningDate,
            IsActive = dto.IsActive,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow
        };

        var created = await repo.CreateAsync(employee);
        return MapToDto(created);
    }

    public async Task<EmployeeDto?> UpdateAsync(int id, UpdateEmployeeDto dto, string modifiedBy)
    {
        var employee = await repo.GetByIdAsync(id);
        if (employee == null) return null;

        var existingEmail = await repo.GetByEmailAsync(dto.Email);
        if (existingEmail != null && existingEmail.EmployeeId != id)
            throw new InvalidOperationException("Another employee with this email already exists.");

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.Department = dto.Department;
        employee.Designation = dto.Designation;
        employee.JoiningDate = dto.JoiningDate;
        employee.IsActive = dto.IsActive;
        employee.ModifiedBy = modifiedBy;
        employee.ModifiedOn = DateTime.UtcNow;

        var updated = await repo.UpdateAsync(employee);
        return MapToDto(updated);
    }

    public Task<bool> DeleteAsync(int id) => repo.DeleteAsync(id);
    public Task<DashboardDto> GetDashboardStatsAsync() => repo.GetDashboardStatsAsync();
    public Task<IEnumerable<string>> GetDepartmentsAsync() => repo.GetDepartmentsAsync();

    private static EmployeeDto MapToDto(Employee e) => new()
    {
        EmployeeId = e.EmployeeId,
        EmployeeCode = e.EmployeeCode,
        FirstName = e.FirstName,
        LastName = e.LastName,
        Email = e.Email,
        Department = e.Department,
        Designation = e.Designation,
        JoiningDate = e.JoiningDate,
        IsActive = e.IsActive,
        CreatedOn = e.CreatedOn,
        ModifiedOn = e.ModifiedOn,
        CreatedBy = e.CreatedBy,
        ModifiedBy = e.ModifiedBy
    };
}
