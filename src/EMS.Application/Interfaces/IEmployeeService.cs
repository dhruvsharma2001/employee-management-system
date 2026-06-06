using EMS.Application.Common;
using EMS.Application.DTOs;

namespace EMS.Application.Interfaces;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeDto>> GetAllAsync(EmployeeFilterDto filter);
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto, string createdBy);
    Task<EmployeeDto?> UpdateAsync(int id, UpdateEmployeeDto dto, string modifiedBy);
    Task<bool> DeleteAsync(int id);
    Task<DashboardDto> GetDashboardStatsAsync();
    Task<IEnumerable<string>> GetDepartmentsAsync();
}
