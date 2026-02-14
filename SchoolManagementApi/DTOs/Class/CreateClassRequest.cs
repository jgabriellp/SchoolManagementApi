using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.DTOs.Class;

public class CreateClassRequest
{
    public string Name { get; set; } = string.Empty;
    public ClassType Type { get; set; }
    public string AcademicYearId { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Shift { get; set; } = string.Empty;
}
