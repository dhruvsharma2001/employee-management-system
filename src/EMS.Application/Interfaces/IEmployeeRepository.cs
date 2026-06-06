using EMS.Application.Common;
using EMS.Application.DTOs;
using EMS.Domain.Entities;

namespace EMS.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<PagedResult<Employee>> GetAllAsync(EmployeeFilterDto filter);
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee?> GetByEmailAsync(string email);
    Task<Employee?> GetByCodeAsync(string code);
    Task<Employee> CreateAsync(Employee employee);
    Task<Employee> UpdateAsync(Employee employee);
    Task<bool> DeleteAsync(int id);
    Task<DashboardDto> GetDashboardStatsAsync();
    Task<IEnumerable<string>> GetDepartmentsAsync();
}
