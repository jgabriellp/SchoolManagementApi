using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementApi.DTOs.Attendance;
using SchoolManagementApi.DTOs.Common;
using SchoolManagementApi.Filters;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Controllers;

[ApiController]
[Route("api/classes/{classId}/attendance")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceService _service;

    public AttendanceController(IAttendanceService service)
    {
        _service = service;
    }

    [HttpGet]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator, UserRole.Teacher)]
    public async Task<ActionResult<ApiResponse<AttendanceGridResponse>>> GetMonthlyGrid(
        string classId, [FromQuery] int month, [FromQuery] int year)
    {
        var grid = await _service.GetMonthlyGridAsync(classId, month, year);
        return Ok(ApiResponse<AttendanceGridResponse>.Ok(grid));
    }

    [HttpPost]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator, UserRole.Teacher)]
    public async Task<ActionResult<ApiResponse>> RecordAttendance(
        string classId, [FromBody] RecordAttendanceRequest request)
    {
        await _service.RecordAttendanceAsync(classId, request);
        return Ok(ApiResponse.Ok("Attendance recorded."));
    }

    [HttpGet("annual-summary")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator, UserRole.Teacher)]
    public async Task<ActionResult<ApiResponse<List<StudentAnnualAttendanceSummary>>>> GetAnnualSummary(
        string classId, [FromQuery] int year)
    {
        var summary = await _service.GetAnnualSummaryAsync(classId, year);
        return Ok(ApiResponse<List<StudentAnnualAttendanceSummary>>.Ok(summary));
    }
}
