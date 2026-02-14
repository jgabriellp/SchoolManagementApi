using SchoolManagementApi.DTOs.Report;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Services;

public class DevelopmentReportService : IDevelopmentReportService
{
    private readonly IDevelopmentReportRepository _reportRepo;
    private readonly IClassRepository _classRepo;
    private readonly IUserRepository _userRepo;
    private readonly IAcademicYearRepository _academicYearRepo;

    public DevelopmentReportService(
        IDevelopmentReportRepository reportRepo,
        IClassRepository classRepo,
        IUserRepository userRepo,
        IAcademicYearRepository academicYearRepo)
    {
        _reportRepo = reportRepo;
        _classRepo = classRepo;
        _userRepo = userRepo;
        _academicYearRepo = academicYearRepo;
    }

    public async Task<List<DevelopmentReportResponse>> GetByClassBimesterAsync(string classId, Bimester bimester)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");

        var reports = await _reportRepo.GetByClassBimesterAsync(classId, cls.AcademicYearId, bimester);
        var studentIds = reports.Select(r => r.StudentId).Distinct().ToList();
        var students = studentIds.Any() ? await _userRepo.GetByIdsAsync(studentIds) : new List<User>();
        var studentDict = students.ToDictionary(s => s.Id, s => s.FullName);

        return reports.Select(r => MapToResponse(r, studentDict.GetValueOrDefault(r.StudentId, ""), cls.Name)).ToList();
    }

    public async Task<DevelopmentReportResponse> CreateOrUpdateAsync(string classId, CreateDevelopmentReportRequest request)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");

        var existing = await _reportRepo.GetAsync(request.StudentId, classId, cls.AcademicYearId, request.Bimester);

        if (existing != null)
        {
            existing.ReportText = request.ReportText;
            await _reportRepo.UpdateAsync(existing);

            var studentName = (await _userRepo.GetByIdAsync(request.StudentId))?.FullName ?? "";
            return MapToResponse(existing, studentName, cls.Name);
        }

        var report = new DevelopmentReport
        {
            StudentId = request.StudentId,
            ClassId = classId,
            AcademicYearId = cls.AcademicYearId,
            Bimester = request.Bimester,
            ReportText = request.ReportText
        };

        await _reportRepo.CreateAsync(report);

        var name = (await _userRepo.GetByIdAsync(request.StudentId))?.FullName ?? "";
        return MapToResponse(report, name, cls.Name);
    }

    public async Task<DevelopmentReportResponse> SignReportAsync(string reportId, string signedBy, UserRole role)
    {
        var report = await _reportRepo.GetByIdAsync(reportId)
            ?? throw new KeyNotFoundException("Report not found.");

        if (report.Signatures.Any(s => s.Role == role))
            throw new ArgumentException($"Report already signed by {role}.");

        report.Signatures.Add(new ReportSignature
        {
            SignedBy = signedBy,
            Role = role,
            SignedAt = DateTime.UtcNow
        });

        await _reportRepo.UpdateAsync(report);

        var cls = await _classRepo.GetByIdAsync(report.ClassId);
        var studentName = (await _userRepo.GetByIdAsync(report.StudentId))?.FullName ?? "";
        return MapToResponse(report, studentName, cls?.Name ?? "");
    }

    private static DevelopmentReportResponse MapToResponse(DevelopmentReport r, string studentName, string className) => new()
    {
        Id = r.Id,
        StudentId = r.StudentId,
        StudentName = studentName,
        ClassId = r.ClassId,
        ClassName = className,
        Bimester = r.Bimester.ToString(),
        ReportText = r.ReportText,
        Signatures = r.Signatures.Select(s => new SignatureResponse
        {
            SignedBy = s.SignedBy,
            Role = s.Role.ToString(),
            SignedAt = s.SignedAt
        }).ToList(),
        CreatedAt = r.CreatedAt,
        UpdatedAt = r.UpdatedAt
    };
}
