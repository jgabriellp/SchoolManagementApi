using SchoolManagementApi.DTOs.Auth;

namespace SchoolManagementApi.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> SuperAdminLoginAsync(LoginRequest request);
    Task<LoginResponse> SchoolLoginAsync(LoginRequest request, string? schoolId);
    Task<LoginResponse> RefreshTokenAsync(string refreshToken, string? schoolId);
}
