namespace SchoolManagementApi.DTOs.Grade;

public class StudentGradeEntry
{
    public string StudentId { get; set; } = string.Empty;

    /// <summary>
    /// Key = unit number (1, 2, 3...), Value = grade.
    /// Only include units being updated.
    /// </summary>
    public Dictionary<string, decimal> UnitGrades { get; set; } = new();

    public decimal? RecoveryGrade { get; set; }
}

public class RecordGradeRequest
{
    public List<StudentGradeEntry> Entries { get; set; } = new();
}
