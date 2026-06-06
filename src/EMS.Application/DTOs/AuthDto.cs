using System.ComponentModel.DataAnnotations;

namespace EMS.Application.DTOs;

public class LoginDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class DashboardDto
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int InactiveEmployees { get; set; }
    public IEnumerable<DepartmentCountDto> ByDepartment { get; set; } = [];
}

public class DepartmentCountDto
{
    public string Department { get; set; } = string.Empty;
    public int Count { get; set; }
}
