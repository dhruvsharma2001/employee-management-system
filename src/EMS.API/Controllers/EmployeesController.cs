using System.Security.Claims;
using EMS.Application.DTOs;
using EMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class EmployeesController(IEmployeeService service) : ControllerBase
{
    private string CurrentUser => User.FindFirstValue(ClaimTypes.Name) ?? "system";

    /// <summary>Get all employees with optional search/filter/pagination</summary>
    [HttpGet]
    [ProducesResponseType(200)]
    public async Task<IActionResult> GetAll([FromQuery] EmployeeFilterDto filter)
    {
        var result = await service.GetAllAsync(filter);
        return Ok(result);
    }

    /// <summary>Get employee by ID</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmployeeDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var emp = await service.GetByIdAsync(id);
        return emp == null ? NotFound(new { message = "Employee not found." }) : Ok(emp);
    }

    /// <summary>Create a new employee (Admin only)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(EmployeeDto), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        try
        {
            var emp = await service.CreateAsync(dto, CurrentUser);
            return CreatedAtAction(nameof(GetById), new { id = emp.EmployeeId }, emp);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Update an employee (Admin only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(EmployeeDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto)
    {
        try
        {
            var emp = await service.UpdateAsync(id, dto, CurrentUser);
            return emp == null ? NotFound(new { message = "Employee not found." }) : Ok(emp);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Delete an employee (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await service.DeleteAsync(id);
        return deleted ? NoContent() : NotFound(new { message = "Employee not found." });
    }

    /// <summary>Get list of departments for filter dropdown</summary>
    [HttpGet("departments")]
    [ProducesResponseType(typeof(IEnumerable<string>), 200)]
    public async Task<IActionResult> GetDepartments()
    {
        var depts = await service.GetDepartmentsAsync();
        return Ok(depts);
    }
}
