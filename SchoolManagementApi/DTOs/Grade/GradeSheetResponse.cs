namespace SchoolManagementApi.DTOs.Grade;

public class StudentGradeRow
{
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? RegistrationNumber { get; set; }

    /// <summary>
    /// Key = unit number (1, 2, 3...), Value = grade.
    /// </summary>
    public Dictionary<string, decimal> UnitGrades { get; set; } = new();

    public decimal? Semester1Average { get; set; }
    public decimal? Semester2Average { get; set; }
    public decimal? AnnualAverage { get; set; }
    public decimal? RecoveryGrade { get; set; }
    public decimal? FinalGrade { get; set; }
}

public class GradeSheetResponse
{
    public string ClassId { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int UnitsPerSemester { get; set; }
    public int TotalUnits { get; set; }
    public List<StudentGradeRow> Students { get; set; } = new();
}
