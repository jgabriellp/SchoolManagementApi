using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementApi.Filters;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Services;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Controllers;

[ApiController]
[Route("api/pdf")]
[Authorize]
[RoleAuthorize(UserRole.Admin, UserRole.Coordinator, UserRole.Teacher)]
public class PdfController : ControllerBase
{
    private readonly PdfGenerationService _pdfService;
    private readonly IAttendanceService _attendanceService;
    private readonly IGradeService _gradeService;
    private readonly IDevelopmentReportService _reportService;
    private readonly IClassService _classService;

    public PdfController(
        PdfGenerationService pdfService,
        IAttendanceService attendanceService,
        IGradeService gradeService,
        IDevelopmentReportService reportService,
        IClassService classService)
    {
        _pdfService = pdfService;
        _attendanceService = attendanceService;
        _gradeService = gradeService;
        _reportService = reportService;
        _classService = classService;
    }

    [HttpGet("classes/{classId}/attendance-sheet")]
    public async Task<IActionResult> GetAttendanceSheet(
        string classId, [FromQuery] int month, [FromQuery] int year)
    {
        var grid = await _attendanceService.GetMonthlyGridAsync(classId, month, year);
        var pdf = _pdfService.GenerateAttendanceSheet(grid);
        return File(pdf, "application/pdf", $"frequencia_{grid.ClassName}_{month:00}_{year}.pdf");
    }

    [HttpGet("classes/{classId}/grade-sheet")]
    public async Task<IActionResult> GetGradeSheet(
        string classId, [FromQuery] string subjectId)
    {
        var sheet = await _gradeService.GetGradeSheetAsync(classId, subjectId);
        var pdf = _pdfService.GenerateGradeSheet(sheet);
        return File(pdf, "application/pdf", $"notas_{sheet.ClassName}_{sheet.SubjectName}.pdf");
    }

    [HttpGet("classes/{classId}/reports")]
    public async Task<IActionResult> GetReportsPdf(
        string classId, [FromQuery] Bimester bimester)
    {
        var cls = await _classService.GetByIdAsync(classId);
        var reports = await _reportService.GetByClassBimesterAsync(classId, bimester);
        var pdf = _pdfService.GenerateDevelopmentReport(reports, cls.Name);
        return File(pdf, "application/pdf", $"pareceres_{cls.Name}_{bimester}.pdf");
    }

    [HttpGet("classes/{classId}/full-diary")]
    public async Task<IActionResult> GetFullDiary(
        string classId, [FromQuery] int month, [FromQuery] int year,
        [FromQuery] string? subjectId, [FromQuery] Bimester? bimester)
    {
        var cls = await _classService.GetByIdAsync(classId);
        var attendance = await _attendanceService.GetMonthlyGridAsync(classId, month, year);

        var grades = subjectId != null
            ? await _gradeService.GetGradeSheetAsync(classId, subjectId)
            : null;

        var reports = bimester.HasValue
            ? await _reportService.GetByClassBimesterAsync(classId, bimester.Value)
            : null;

        var pdf = _pdfService.GenerateFullDiary(attendance, grades, reports, cls.Name);
        return File(pdf, "application/pdf", $"diario_{cls.Name}_{month:00}_{year}.pdf");
    }
}
