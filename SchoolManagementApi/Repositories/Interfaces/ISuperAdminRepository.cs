using SchoolManagementApi.Models.Admin;

namespace SchoolManagementApi.Repositories.Interfaces;

public interface ISuperAdminRepository
{
    Task<SuperAdminUser?> GetByEmailAsync(string email);
    Task<SuperAdminUser?> GetByIdAsync(string id);
    Task<SuperAdminUser?> GetByRefreshTokenAsync(string refreshToken);
    Task CreateAsync(SuperAdminUser user);
    Task UpdateRefreshTokenAsync(string id, string? refreshToken, DateTime? expiryTime);
}
