using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementApi.DTOs.Common;
using SchoolManagementApi.DTOs.Grade;
using SchoolManagementApi.Filters;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Controllers;

[ApiController]
[Route("api/classes/{classId}/grades")]
[Authorize]
public class GradesController : ControllerBase
{
    private readonly IGradeService _service;

    public GradesController(IGradeService service)
    {
        _service = service;
    }

    [HttpGet]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator, UserRole.Teacher)]
    public async Task<ActionResult<ApiResponse<GradeSheetResponse>>> GetGradeSheet(
        string classId, [FromQuery] string subjectId)
    {
        var sheet = await _service.GetGradeSheetAsync(classId, subjectId);
        return Ok(ApiResponse<GradeSheetResponse>.Ok(sheet));
    }

    [HttpPost]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator, UserRole.Teacher)]
    public async Task<ActionResult<ApiResponse>> RecordGrades(
        string classId, [FromQuery] string subjectId, [FromBody] RecordGradeRequest request)
    {
        await _service.RecordGradesAsync(classId, subjectId, request);
        return Ok(ApiResponse.Ok("Grades recorded and averages calculated."));
    }
}
