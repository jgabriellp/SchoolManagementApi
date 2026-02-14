using SchoolManagementApi.Models.Tenant;

namespace SchoolManagementApi.Repositories.Interfaces;

public interface IAttendanceRepository
{
    Task<AttendanceRecord?> GetAsync(string studentId, string classId, int month, int year);
    Task<List<AttendanceRecord>> GetByClassMonthAsync(string classId, int month, int year);
    Task<List<AttendanceRecord>> GetByStudentYearAsync(string studentId, string classId, int year);
    Task UpsertAsync(AttendanceRecord record);
}
