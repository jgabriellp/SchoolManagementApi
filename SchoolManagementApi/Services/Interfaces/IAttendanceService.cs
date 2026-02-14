using SchoolManagementApi.DTOs.Attendance;

namespace SchoolManagementApi.Services.Interfaces;

public interface IAttendanceService
{
    Task<AttendanceGridResponse> GetMonthlyGridAsync(string classId, int month, int year);
    Task RecordAttendanceAsync(string classId, RecordAttendanceRequest request);
    Task<List<StudentAnnualAttendanceSummary>> GetAnnualSummaryAsync(string classId, int year);
}
