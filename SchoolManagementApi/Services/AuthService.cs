using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SchoolManagementApi.Configuration;
using SchoolManagementApi.DTOs.Auth;
using SchoolManagementApi.Infrastructure.Auth;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Tenant;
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
    private readonly MongoDbContext _adminContext;
    private readonly TenantMongoDbFactory _tenantFactory;

    public AuthService(
        ISuperAdminRepository superAdminRepo,
        IUserRepository userRepo,
        ISchoolRepository schoolRepo,
        JwtTokenGenerator jwtGenerator,
        IOptions<JwtSettings> jwtSettings,
        MongoDbContext adminContext,
        TenantMongoDbFactory tenantFactory)
    {
        _superAdminRepo = superAdminRepo;
        _userRepo = userRepo;
        _schoolRepo = schoolRepo;
        _jwtGenerator = jwtGenerator;
        _jwtSettings = jwtSettings.Value;
        _adminContext = adminContext;
        _tenantFactory = tenantFactory;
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

    public async Task<LoginResponse> SchoolLoginAsync(LoginRequest request, string? schoolId)
    {
        // If schoolId not provided, resolve from user_school_mappings
        if (string.IsNullOrEmpty(schoolId))
        {
            var mapping = await _adminContext.UserSchoolMappings
                .Find(m => m.Email == request.Email)
                .FirstOrDefaultAsync();

            if (mapping == null)
                throw new UnauthorizedAccessException("Invalid email or password.");

            schoolId = mapping.SchoolId;
        }

        var school = await _schoolRepo.GetByIdAsync(schoolId)
            ?? throw new KeyNotFoundException("School not found.");

        if (!school.IsActive)
            throw new UnauthorizedAccessException("School is inactive.");

        // Access tenant DB directly to avoid dependency on TenantContext
        var tenantDb = _tenantFactory.GetDatabase(school.DatabaseName);
        var usersCollection = tenantDb.GetCollection<User>("users");

        var user = await usersCollection
            .Find(u => u.Email == request.Email)
            .FirstOrDefaultAsync();

        if (user == null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("User account is inactive.");

        var (token, expiresAt) = _jwtGenerator.GenerateAccessToken(
            user.Id, user.Email, user.Role.ToString(), school.Id, school.Slug);
        var refreshToken = _jwtGenerator.GenerateRefreshToken();

        await usersCollection.UpdateOneAsync(
            u => u.Id == user.Id,
            Builders<User>.Update
                .Set(u => u.RefreshToken, refreshToken)
                .Set(u => u.RefreshTokenExpiryTime, DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays)));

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
