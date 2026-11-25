
using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.DTOs.Users;

public class CreateUserRequest
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime? DateOfJoining { get; set; }

    public bool ActiveStatus { get; set; } = true;

    [StringLength(250)]
    public string? Address { get; set; }
}
