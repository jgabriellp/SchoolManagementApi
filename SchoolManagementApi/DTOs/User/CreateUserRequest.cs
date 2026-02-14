using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.DTOs.User;

public class CreateUserRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string? Cpf { get; set; }
    public string? Phone { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? ParentName { get; set; }
}
