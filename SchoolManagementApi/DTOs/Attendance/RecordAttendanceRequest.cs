using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.DTOs.Attendance;

public class StudentDayAttendance
{
    public string StudentId { get; set; } = string.Empty;
    public AttendanceStatus Status { get; set; }
}

public class RecordAttendanceRequest
{
    public int Day { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public List<StudentDayAttendance> Entries { get; set; } = new();
}
