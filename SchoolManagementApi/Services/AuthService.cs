using Microsoft.Extensions.Options;
using SchoolManagementApi.Configuration;
using SchoolManagementApi.DTOs.Auth;
using SchoolManagementApi.Infrastructure.Auth;
using SchoolManagementApi.Repositories.Interfaces;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Services;

public class AuthService : IAuthService
{
    private readonly ISuperAdminRepository _superAdminRepo;
    private readonly IUserRepository _userRepo;
    private readonly ISchoolRepository _schoolRepo;
    private readonly JwtTokenGenerator _jwtGenerator;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        ISuperAdminRepository superAdminRepo,
        IUserRepository userRepo,
        ISchoolRepository schoolRepo,
        JwtTokenGenerator jwtGenerator,
        IOptions<JwtSettings> jwtSettings)
    {
        _superAdminRepo = superAdminRepo;
        _userRepo = userRepo;
        _schoolRepo = schoolRepo;
        _jwtGenerator = jwtGenerator;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<LoginResponse> SuperAdminLoginAsync(LoginRequest request)
    {
        var admin = await _superAdminRepo.GetByEmailAsync(request.Email);
        if (admin == null || !PasswordHasher.Verify(request.Password, admin.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var (token, expiresAt) = _jwtGenerator.GenerateAccessToken(
            admin.Id, admin.Email, admin.Role.ToString());
        var refreshToken = _jwtGenerator.GenerateRefreshToken();

        await _superAdminRepo.UpdateRefreshTokenAsync(
            admin.Id, refreshToken, DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays));

        return new LoginResponse
        {
            AccessToken = token,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = new UserInfo
            {
                Id = admin.Id,
                FullName = admin.FullName,
                Email = admin.Email,
                Role = admin.Role.ToString()
            }
        };
    }

    public async Task<LoginResponse> SchoolLoginAsync(LoginRequest request, string schoolId)
    {
        var school = await _schoolRepo.GetByIdAsync(schoolId)
            ?? throw new KeyNotFoundException("School not found.");

        if (!school.IsActive)
            throw new UnauthorizedAccessException("School is inactive.");

        var user = await _userRepo.GetByEmailAsync(request.Email);
        if (user == null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("User account is inactive.");

        var (token, expiresAt) = _jwtGenerator.GenerateAccessToken(
            user.Id, user.Email, user.Role.ToString(), school.Id, school.Slug);
        var refreshToken = _jwtGenerator.GenerateRefreshToken();

        await _userRepo.UpdateRefreshTokenAsync(
            user.Id, refreshToken, DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays));

        return new LoginResponse
        {
            AccessToken = token,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = new UserInfo
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.ToString(),
                SchoolId = school.Id,
                SchoolSlug = school.Slug
            }
        };
    }

    public async Task<LoginResponse> RefreshTokenAsync(string refreshToken, string? schoolId)
    {
        if (string.IsNullOrEmpty(schoolId))
        {
            // Super admin refresh
            var admin = await _superAdminRepo.GetByRefreshTokenAsync(refreshToken);
            if (admin == null || admin.RefreshTokenExpiryTime < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            var (token, expiresAt) = _jwtGenerator.GenerateAccessToken(
                admin.Id, admin.Email, admin.Role.ToString());
            var newRefreshToken = _jwtGenerator.GenerateRefreshToken();

            await _superAdminRepo.UpdateRefreshTokenAsync(
                admin.Id, newRefreshToken, DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays));

            return new LoginResponse
            {
                AccessToken = token,
                RefreshToken = newRefreshToken,
                ExpiresAt = expiresAt,
                User = new UserInfo
                {
                    Id = admin.Id,
                    FullName = admin.FullName,
                    Email = admin.Email,
                    Role = admin.Role.ToString()
                }
            };
        }
        else
        {
            // School user refresh
            var school = await _schoolRepo.GetByIdAsync(schoolId)
                ?? throw new KeyNotFoundException("School not found.");

            var user = await _userRepo.GetByRefreshTokenAsync(refreshToken);
            if (user == null || user.RefreshTokenExpiryTime < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            var (token, expiresAt) = _jwtGenerator.GenerateAccessToken(
                user.Id, user.Email, user.Role.ToString(), school.Id, school.Slug);
            var newRefreshToken = _jwtGenerator.GenerateRefreshToken();

            await _userRepo.UpdateRefreshTokenAsync(
                user.Id, newRefreshToken, DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays));

            return new LoginResponse
            {
                AccessToken = token,
                RefreshToken = newRefreshToken,
                ExpiresAt = expiresAt,
                User = new UserInfo
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    Role = user.Role.ToString(),
                    SchoolId = school.Id,
                    SchoolSlug = school.Slug
                }
            };
        }
    }
}
