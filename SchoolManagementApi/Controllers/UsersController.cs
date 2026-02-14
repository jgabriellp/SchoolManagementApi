using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementApi.DTOs.Common;
using SchoolManagementApi.DTOs.User;
using SchoolManagementApi.Filters;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<List<UserResponse>>>> GetAll([FromQuery] UserRole? role)
    {
        var users = role.HasValue
            ? await _userService.GetByRoleAsync(role.Value)
            : await _userService.GetAllAsync();
        return Ok(ApiResponse<List<UserResponse>>.Ok(users));
    }

    [HttpGet("{id}")]
    [RoleAuthorize(UserRole.Admin, UserRole.Coordinator)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> GetById(string id)
    {
        var user = await _userService.GetByIdAsync(id);
        return Ok(ApiResponse<UserResponse>.Ok(user));
    }

    [HttpPost]
    [RoleAuthorize(UserRole.Admin)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Create([FromBody] CreateUserRequest request)
    {
        var user = await _userService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = user.Id },
            ApiResponse<UserResponse>.Ok(user, "User created successfully."));
    }

    [HttpPut("{id}")]
    [RoleAuthorize(UserRole.Admin)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Update(string id, [FromBody] UpdateUserRequest request)
    {
        var user = await _userService.UpdateAsync(id, request);
        return Ok(ApiResponse<UserResponse>.Ok(user, "User updated successfully."));
    }

    [HttpPatch("{id}/toggle-active")]
    [RoleAuthorize(UserRole.Admin)]
    public async Task<ActionResult<ApiResponse>> ToggleActive(string id)
    {
        await _userService.ToggleActiveAsync(id);
        return Ok(ApiResponse.Ok("User active status toggled."));
    }
}
