using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementApi.DTOs.Common;
using SchoolManagementApi.DTOs.School;
using SchoolManagementApi.Filters;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Controllers;

[ApiController]
[Route("api/schools")]
[Authorize]
[RoleAuthorize(UserRole.SuperAdmin)]
public class SchoolsController : ControllerBase
{
    private readonly ISchoolService _schoolService;

    public SchoolsController(ISchoolService schoolService)
    {
        _schoolService = schoolService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<SchoolResponse>>>> GetAll()
    {
        var schools = await _schoolService.GetAllAsync();
        return Ok(ApiResponse<List<SchoolResponse>>.Ok(schools));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<SchoolResponse>>> GetById(string id)
    {
        var school = await _schoolService.GetByIdAsync(id);
        return Ok(ApiResponse<SchoolResponse>.Ok(school));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<SchoolResponse>>> Create([FromBody] CreateSchoolRequest request)
    {
        var school = await _schoolService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = school.Id },
            ApiResponse<SchoolResponse>.Ok(school, "School created successfully."));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<SchoolResponse>>> Update(string id, [FromBody] CreateSchoolRequest request)
    {
        var school = await _schoolService.UpdateAsync(id, request);
        return Ok(ApiResponse<SchoolResponse>.Ok(school, "School updated successfully."));
    }

    [HttpPatch("{id}/toggle-active")]
    public async Task<ActionResult<ApiResponse>> ToggleActive(string id)
    {
        await _schoolService.ToggleActiveAsync(id);
        return Ok(ApiResponse.Ok("School active status toggled."));
    }
}
