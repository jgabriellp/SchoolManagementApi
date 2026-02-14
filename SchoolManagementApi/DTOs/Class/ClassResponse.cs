namespace SchoolManagementApi.DTOs.Class;

public class TeacherAssignmentResponse
{
    public string TeacherId { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
}

public class StudentSummary
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? RegistrationNumber { get; set; }
}

public class ClassResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string AcademicYearId { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Shift { get; set; } = string.Empty;
    public List<TeacherAssignmentResponse> TeacherAssignments { get; set; } = new();
    public List<StudentSummary> Students { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}
