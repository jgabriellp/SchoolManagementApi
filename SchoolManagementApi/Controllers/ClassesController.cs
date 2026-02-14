using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementApi.DTOs.Class;
using SchoolManagementApi.DTOs.Common;
using SchoolManagementApi.Filters;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Controllers;

[ApiController]
[Route("api/classes")]
[Authorize]
public class ClassesController : ControllerBase
{
    private readonly IClassService _service;

    public ClassesController(IClassService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ClassResponse>>>> GetAll([FromQuery] string? academicYearId)
    {
        var classes = !string.IsNullOrEmpty(academicYearId)
            ? await _service.GetByAcademicYearAsync(academicYearId)
            : await _service.GetAllAsync();
        return Ok(ApiResponse<List<ClassResponse>>.Ok(classes));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ClassResponse>>> GetById(string id)
    {
        var cls = await _service.GetByIdAsync(id);
        return Ok(ApiResponse<ClassResponse>.Ok(cls));
    }

    [HttpPost]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<ClassResponse>>> Create([FromBody] CreateClassRequest request)
    {
        var cls = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = cls.Id },
            ApiResponse<ClassResponse>.Ok(cls, "Class created."));
    }

    [HttpPost("{id}/teachers")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<ClassResponse>>> AssignTeacher(string id, [FromBody] AssignTeacherRequest request)
    {
        var cls = await _service.AssignTeacherAsync(id, request);
        return Ok(ApiResponse<ClassResponse>.Ok(cls, "Teacher assigned."));
    }

    [HttpDelete("{id}/teachers")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<ClassResponse>>> RemoveTeacher(
        string id, [FromQuery] string teacherId, [FromQuery] string subjectId)
    {
        var cls = await _service.RemoveTeacherAssignmentAsync(id, teacherId, subjectId);
        return Ok(ApiResponse<ClassResponse>.Ok(cls, "Teacher removed."));
    }

    [HttpPost("{id}/students")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<ClassResponse>>> EnrollStudents(string id, [FromBody] EnrollStudentsRequest request)
    {
        var cls = await _service.EnrollStudentsAsync(id, request);
        return Ok(ApiResponse<ClassResponse>.Ok(cls, "Students enrolled."));
    }

    [HttpDelete("{id}/students/{studentId}")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<ClassResponse>>> RemoveStudent(string id, string studentId)
    {
        var cls = await _service.RemoveStudentAsync(id, studentId);
        return Ok(ApiResponse<ClassResponse>.Ok(cls, "Student removed."));
    }
}
