using EMS.Application.DTOs;
using EMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class DashboardController(IEmployeeService service) : ControllerBase
{
    /// <summary>Get dashboard statistics</summary>
    [HttpGet]
    [ProducesResponseType(typeof(DashboardDto), 200)]
    public async Task<IActionResult> GetStats()
    {
        var stats = await service.GetDashboardStatsAsync();
        return Ok(stats);
    }
}
