using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementApi.DTOs.Common;
using SchoolManagementApi.DTOs.Curriculum;
using SchoolManagementApi.Filters;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Controllers;

[ApiController]
[Route("api/curriculum")]
[Authorize]
public class CurriculumController : ControllerBase
{
    private readonly ICurriculumService _service;

    public CurriculumController(ICurriculumService service)
    {
        _service = service;
    }

    // --- Areas ---

    [HttpGet("areas")]
    public async Task<ActionResult<ApiResponse<List<CurriculumAreaResponse>>>> GetAllAreas()
    {
        var areas = await _service.GetAllAreasAsync();
        return Ok(ApiResponse<List<CurriculumAreaResponse>>.Ok(areas));
    }

    [HttpPost("areas")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<CurriculumAreaResponse>>> CreateArea([FromBody] CurriculumAreaRequest request)
    {
        var area = await _service.CreateAreaAsync(request);
        return Created("", ApiResponse<CurriculumAreaResponse>.Ok(area, "Curriculum area created."));
    }

    [HttpPut("areas/{id}")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<CurriculumAreaResponse>>> UpdateArea(string id, [FromBody] CurriculumAreaRequest request)
    {
        var area = await _service.UpdateAreaAsync(id, request);
        return Ok(ApiResponse<CurriculumAreaResponse>.Ok(area, "Curriculum area updated."));
    }

    // --- Subjects ---

    [HttpGet("subjects")]
    public async Task<ActionResult<ApiResponse<List<SubjectResponse>>>> GetAllSubjects([FromQuery] string? curriculumAreaId)
    {
        var subjects = !string.IsNullOrEmpty(curriculumAreaId)
            ? await _service.GetSubjectsByAreaAsync(curriculumAreaId)
            : await _service.GetAllSubjectsAsync();
        return Ok(ApiResponse<List<SubjectResponse>>.Ok(subjects));
    }

    [HttpPost("subjects")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> CreateSubject([FromBody] SubjectRequest request)
    {
        var subject = await _service.CreateSubjectAsync(request);
        return Created("", ApiResponse<SubjectResponse>.Ok(subject, "Subject created."));
    }

    [HttpPut("subjects/{id}")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> UpdateSubject(string id, [FromBody] SubjectRequest request)
    {
        var subject = await _service.UpdateSubjectAsync(id, request);
        return Ok(ApiResponse<SubjectResponse>.Ok(subject, "Subject updated."));
    }
}
