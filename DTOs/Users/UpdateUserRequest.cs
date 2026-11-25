
using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.DTOs.Users;

public class UpdateUserRequest
{
    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime? DateOfJoining { get; set; }

    public bool ActiveStatus { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }
}
