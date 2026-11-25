
namespace TaskManagementSystem.DTOs.Users;

public class UserDto
{
    public int EmployeeId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime DateOfJoining { get; set; }

    public bool ActiveStatus { get; set; }

    public string? Address { get; set; }
}
