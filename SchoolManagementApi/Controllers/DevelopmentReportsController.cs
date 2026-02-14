using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementApi.DTOs.Common;
using SchoolManagementApi.DTOs.Report;
using SchoolManagementApi.Filters;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Controllers;

[ApiController]
[Route("api/classes/{classId}/reports")]
[Authorize]
public class DevelopmentReportsController : ControllerBase
{
    private readonly IDevelopmentReportService _service;

    public DevelopmentReportsController(IDevelopmentReportService service)
    {
        _service = service;
    }

    [HttpGet]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator, UserRole.Teacher)]
    public async Task<ActionResult<ApiResponse<List<DevelopmentReportResponse>>>> GetByBimester(
        string classId, [FromQuery] Bimester bimester)
    {
        var reports = await _service.GetByClassBimesterAsync(classId, bimester);
        return Ok(ApiResponse<List<DevelopmentReportResponse>>.Ok(reports));
    }

    [HttpPost]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator, UserRole.Teacher)]
    public async Task<ActionResult<ApiResponse<DevelopmentReportResponse>>> CreateOrUpdate(
        string classId, [FromBody] CreateDevelopmentReportRequest request)
    {
        var report = await _service.CreateOrUpdateAsync(classId, request);
        return Ok(ApiResponse<DevelopmentReportResponse>.Ok(report, "Report saved."));
    }

    [HttpPost("{reportId}/sign")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator, UserRole.Teacher)]
    public async Task<ActionResult<ApiResponse<DevelopmentReportResponse>>> SignReport(string classId, string reportId)
    {
        var userName = User.FindFirst(ClaimTypes.Name)?.Value
            ?? User.FindFirst("sub")?.Value ?? "Unknown";
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

        if (!Enum.TryParse<UserRole>(roleClaim, out var role))
            return Forbid();

        var report = await _service.SignReportAsync(reportId, userName, role);
        return Ok(ApiResponse<DevelopmentReportResponse>.Ok(report, "Report signed."));
    }
}
