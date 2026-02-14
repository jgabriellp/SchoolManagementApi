namespace SchoolManagementApi.DTOs.User;

public class UpdateUserRequest
{
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? ParentName { get; set; }
    public bool? IsActive { get; set; }
}
