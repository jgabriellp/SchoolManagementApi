using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.DTOs.Attendance;

public class StudentAttendanceRow
{
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? RegistrationNumber { get; set; }
    public Dictionary<string, AttendanceStatus> Days { get; set; } = new();
    public int TotalAbsences { get; set; }
    public int TotalPresences { get; set; }
    public int TotalJustified { get; set; }
}

public class AttendanceGridResponse
{
    public string ClassId { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public int Month { get; set; }
    public int Year { get; set; }
    public List<StudentAttendanceRow> Students { get; set; } = new();
}

public class StudentAnnualAttendanceSummary
{
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int TotalAbsences { get; set; }
    public int TotalPresences { get; set; }
    public int TotalJustified { get; set; }
    public int TotalSchoolDays { get; set; }
    public decimal AttendancePercentage { get; set; }
}
