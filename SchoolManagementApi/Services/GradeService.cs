using SchoolManagementApi.DTOs.Grade;
using SchoolManagementApi.Infrastructure.Auth;
using SchoolManagementApi.Models.Admin;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Services;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _gradeRepo;
    private readonly IClassRepository _classRepo;
    private readonly IUserRepository _userRepo;
    private readonly ISubjectRepository _subjectRepo;
    private readonly IAcademicYearRepository _academicYearRepo;
    private readonly ISchoolRepository _schoolRepo;
    private readonly TenantContext _tenantContext;

    public GradeService(
        IGradeRepository gradeRepo,
        IClassRepository classRepo,
        IUserRepository userRepo,
        ISubjectRepository subjectRepo,
        IAcademicYearRepository academicYearRepo,
        ISchoolRepository schoolRepo,
        TenantContext tenantContext)
    {
        _gradeRepo = gradeRepo;
        _classRepo = classRepo;
        _userRepo = userRepo;
        _subjectRepo = subjectRepo;
        _academicYearRepo = academicYearRepo;
        _schoolRepo = schoolRepo;
        _tenantContext = tenantContext;
    }

    public async Task<GradeSheetResponse> GetGradeSheetAsync(string classId, string subjectId)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");
        var subject = await _subjectRepo.GetByIdAsync(subjectId)
            ?? throw new KeyNotFoundException("Subject not found.");

        var gradingConfig = await GetGradingConfigAsync();
        var records = await _gradeRepo.GetByClassSubjectAsync(classId, subjectId, cls.AcademicYearId);
        var recordDict = records.ToDictionary(r => r.StudentId);

        var students = cls.StudentIds.Any()
            ? await _userRepo.GetByIdsAsync(cls.StudentIds)
            : new List<User>();

        return new GradeSheetResponse
        {
            ClassId = cls.Id,
            ClassName = cls.Name,
            SubjectId = subject.Id,
            SubjectName = subject.Name,
            UnitsPerSemester = gradingConfig.UnitsPerSemester,
            TotalUnits = gradingConfig.TotalUnits,
            Students = students.OrderBy(s => s.FullName).Select(s =>
            {
                recordDict.TryGetValue(s.Id, out var rec);
                return new StudentGradeRow
                {
                    StudentId = s.Id,
                    StudentName = s.FullName,
                    RegistrationNumber = s.RegistrationNumber,
                    UnitGrades = rec?.UnitGrades ?? new Dictionary<string, decimal>(),
                    Semester1Average = rec?.Semester1Average,
                    Semester2Average = rec?.Semester2Average,
                    AnnualAverage = rec?.AnnualAverage,
                    RecoveryGrade = rec?.RecoveryGrade,
                    FinalGrade = rec?.FinalGrade
                };
            }).ToList()
        };
    }

    public async Task RecordGradesAsync(string classId, string subjectId, RecordGradeRequest request)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");
        _ = await _subjectRepo.GetByIdAsync(subjectId)
            ?? throw new KeyNotFoundException("Subject not found.");

        var gradingConfig = await GetGradingConfigAsync();

        foreach (var entry in request.Entries)
        {
            var existing = await _gradeRepo.GetAsync(entry.StudentId, classId, subjectId, cls.AcademicYearId);
            var record = existing ?? new GradeRecord
            {
                StudentId = entry.StudentId,
                ClassId = classId,
                SubjectId = subjectId,
                AcademicYearId = cls.AcademicYearId
            };

            // Merge unit grades
            foreach (var (unit, grade) in entry.UnitGrades)
            {
                record.UnitGrades[unit] = grade;
            }

            if (entry.RecoveryGrade.HasValue)
                record.RecoveryGrade = entry.RecoveryGrade;

            // Recalculate averages based on the school's grading configuration
            CalculateAverages(record, gradingConfig);

            await _gradeRepo.UpsertAsync(record);
        }
    }

    private static void CalculateAverages(GradeRecord record, GradingConfiguration config)
    {
        var unitsPerSemester = config.UnitsPerSemester;
        var totalUnits = config.TotalUnits;

        // Semester 1: units 1..unitsPerSemester
        var sem1Grades = Enumerable.Range(1, unitsPerSemester)
            .Select(u => u.ToString())
            .Where(u => record.UnitGrades.ContainsKey(u))
            .Select(u => record.UnitGrades[u])
            .ToList();

        if (sem1Grades.Count == unitsPerSemester)
            record.Semester1Average = Math.Round(sem1Grades.Average(), 1);

        // Semester 2: units (unitsPerSemester+1)..totalUnits
        var sem2Grades = Enumerable.Range(unitsPerSemester + 1, totalUnits - unitsPerSemester)
            .Select(u => u.ToString())
            .Where(u => record.UnitGrades.ContainsKey(u))
            .Select(u => record.UnitGrades[u])
            .ToList();

        if (sem2Grades.Count == (totalUnits - unitsPerSemester))
            record.Semester2Average = Math.Round(sem2Grades.Average(), 1);

        // Annual average
        if (record.Semester1Average.HasValue && record.Semester2Average.HasValue)
            record.AnnualAverage = Math.Round((record.Semester1Average.Value + record.Semester2Average.Value) / 2, 1);

        // Final grade with recovery
        if (record.AnnualAverage.HasValue)
        {
            if (record.RecoveryGrade.HasValue && record.AnnualAverage < config.MinimumPassingGrade)
                record.FinalGrade = Math.Round(
                    Math.Max(record.AnnualAverage.Value, (record.AnnualAverage.Value + record.RecoveryGrade.Value) / 2), 1);
            else
                record.FinalGrade = record.AnnualAverage;
        }
    }

    private async Task<GradingConfiguration> GetGradingConfigAsync()
    {
        if (_tenantContext.SchoolId == null)
            return new GradingConfiguration();

        var school = await _schoolRepo.GetByIdAsync(_tenantContext.SchoolId);
        return school?.GradingConfig ?? new GradingConfiguration();
    }
}
