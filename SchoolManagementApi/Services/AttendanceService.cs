using SchoolManagementApi.DTOs.Attendance;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendanceRepo;
    private readonly IClassRepository _classRepo;
    private readonly IUserRepository _userRepo;

    public AttendanceService(
        IAttendanceRepository attendanceRepo,
        IClassRepository classRepo,
        IUserRepository userRepo)
    {
        _attendanceRepo = attendanceRepo;
        _classRepo = classRepo;
        _userRepo = userRepo;
    }

    public async Task<AttendanceGridResponse> GetMonthlyGridAsync(string classId, int month, int year)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");

        var records = await _attendanceRepo.GetByClassMonthAsync(classId, month, year);
        var recordDict = records.ToDictionary(r => r.StudentId);

        var students = cls.StudentIds.Any()
            ? await _userRepo.GetByIdsAsync(cls.StudentIds)
            : new List<User>();

        return new AttendanceGridResponse
        {
            ClassId = cls.Id,
            ClassName = cls.Name,
            Month = month,
            Year = year,
            Students = students.OrderBy(s => s.FullName).Select(s =>
            {
                var days = recordDict.TryGetValue(s.Id, out var rec) ? rec.Days : new Dictionary<string, AttendanceStatus>();
                return new StudentAttendanceRow
                {
                    StudentId = s.Id,
                    StudentName = s.FullName,
                    RegistrationNumber = s.RegistrationNumber,
                    Days = days,
                    TotalAbsences = days.Count(d => d.Value == AttendanceStatus.Absent),
                    TotalPresences = days.Count(d => d.Value == AttendanceStatus.Present),
                    TotalJustified = days.Count(d => d.Value == AttendanceStatus.Justified)
                };
            }).ToList()
        };
    }

    public async Task RecordAttendanceAsync(string classId, RecordAttendanceRequest request)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");

        foreach (var entry in request.Entries)
        {
            var existing = await _attendanceRepo.GetAsync(entry.StudentId, classId, request.Month, request.Year);
            var record = existing ?? new AttendanceRecord
            {
                StudentId = entry.StudentId,
                ClassId = classId,
                Month = request.Month,
                Year = request.Year
            };

            record.Days[request.Day.ToString()] = entry.Status;
            await _attendanceRepo.UpsertAsync(record);
        }
    }

    public async Task<List<StudentAnnualAttendanceSummary>> GetAnnualSummaryAsync(string classId, int year)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");

        var students = cls.StudentIds.Any()
            ? await _userRepo.GetByIdsAsync(cls.StudentIds)
            : new List<User>();

        var summaries = new List<StudentAnnualAttendanceSummary>();

        foreach (var student in students.OrderBy(s => s.FullName))
        {
            var records = await _attendanceRepo.GetByStudentYearAsync(student.Id, classId, year);
            var allDays = records.SelectMany(r => r.Days).ToList();

            var totalAbsences = allDays.Count(d => d.Value == AttendanceStatus.Absent);
            var totalPresences = allDays.Count(d => d.Value == AttendanceStatus.Present);
            var totalJustified = allDays.Count(d => d.Value == AttendanceStatus.Justified);
            var totalDays = allDays.Count;

            summaries.Add(new StudentAnnualAttendanceSummary
            {
                StudentId = student.Id,
                StudentName = student.FullName,
                TotalAbsences = totalAbsences,
                TotalPresences = totalPresences,
                TotalJustified = totalJustified,
                TotalSchoolDays = totalDays,
                AttendancePercentage = totalDays > 0
                    ? Math.Round((totalPresences + totalJustified) * 100.0m / totalDays, 1)
                    : 0
            });
        }

        return summaries;
    }
}
