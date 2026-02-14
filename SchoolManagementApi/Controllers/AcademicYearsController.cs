using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementApi.DTOs.AcademicYear;
using SchoolManagementApi.DTOs.Common;
using SchoolManagementApi.Filters;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Controllers;

[ApiController]
[Route("api/academic-years")]
[Authorize]
public class AcademicYearsController : ControllerBase
{
    private readonly IAcademicYearService _service;

    public AcademicYearsController(IAcademicYearService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<AcademicYearResponse>>>> GetAll()
    {
        var years = await _service.GetAllAsync();
        return Ok(ApiResponse<List<AcademicYearResponse>>.Ok(years));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<AcademicYearResponse>>> GetById(string id)
    {
        var year = await _service.GetByIdAsync(id);
        return Ok(ApiResponse<AcademicYearResponse>.Ok(year));
    }

    [HttpPost]
    [RoleAuthorize(UserRole.Admin)]
    public async Task<ActionResult<ApiResponse<AcademicYearResponse>>> Create([FromBody] AcademicYearRequest request)
    {
        var year = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = year.Id },
            ApiResponse<AcademicYearResponse>.Ok(year, "Academic year created."));
    }

    [HttpPut("{id}")]
    [RoleAuthorize(UserRole.Admin)]
    public async Task<ActionResult<ApiResponse<AcademicYearResponse>>> Update(string id, [FromBody] AcademicYearRequest request)
    {
        var year = await _service.UpdateAsync(id, request);
        return Ok(ApiResponse<AcademicYearResponse>.Ok(year, "Academic year updated."));
    }

    [HttpPatch("{id}/set-active")]
    [RoleAuthorize(UserRole.Admin)]
    public async Task<ActionResult<ApiResponse>> SetActive(string id)
    {
        await _service.SetActiveAsync(id);
        return Ok(ApiResponse.Ok("Academic year set as active."));
    }
}
