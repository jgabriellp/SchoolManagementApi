using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementApi.DTOs.Auth;
using SchoolManagementApi.DTOs.Common;
using SchoolManagementApi.Infrastructure.Auth;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly TenantContext _tenantContext;

    public AuthController(IAuthService authService, TenantContext tenantContext)
    {
        _authService = authService;
        _tenantContext = tenantContext;
    }

    [HttpPost("super-admin/login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> SuperAdminLogin([FromBody] LoginRequest request)
    {
        var result = await _authService.SuperAdminLoginAsync(request);
        return Ok(ApiResponse<LoginResponse>.Ok(result, "Login successful."));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> SchoolLogin([FromBody] LoginRequest request)
    {
        var schoolId = Request.Headers["X-School-Id"].FirstOrDefault();
        if (string.IsNullOrEmpty(schoolId))
            return BadRequest(ApiResponse<LoginResponse>.Fail("X-School-Id header is required."));

        var result = await _authService.SchoolLoginAsync(request, schoolId);
        return Ok(ApiResponse<LoginResponse>.Ok(result, "Login successful."));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var schoolId = _tenantContext.SchoolId;
        var result = await _authService.RefreshTokenAsync(request.RefreshToken, schoolId);
        return Ok(ApiResponse<LoginResponse>.Ok(result, "Token refreshed."));
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<ApiResponse<UserInfo>> GetCurrentUser()
    {
        var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                     ?? User.FindFirst("sub")?.Value;
        var email = User.FindFirst(JwtRegisteredClaimNames.Email)?.Value
                    ?? User.FindFirst("email")?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var schoolId = User.FindFirst("school_id")?.Value;
        var schoolSlug = User.FindFirst("school_slug")?.Value;

        var userInfo = new UserInfo
        {
            Id = userId ?? "",
            Email = email ?? "",
            Role = role ?? "",
            SchoolId = schoolId,
            SchoolSlug = schoolSlug
        };

        return Ok(ApiResponse<UserInfo>.Ok(userInfo));
    }
}
