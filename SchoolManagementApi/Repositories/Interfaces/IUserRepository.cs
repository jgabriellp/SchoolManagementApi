using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Models.Tenant;

namespace SchoolManagementApi.Repositories.Interfaces;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
    Task<List<User>> GetByRoleAsync(UserRole role);
    Task<List<User>> GetByIdsAsync(List<string> ids);
    Task<User?> GetByIdAsync(string id);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByRefreshTokenAsync(string refreshToken);
    Task CreateAsync(User user);
    Task UpdateAsync(User user);
    Task UpdateRefreshTokenAsync(string id, string? refreshToken, DateTime? expiryTime);
    Task<bool> ExistsByEmailAsync(string email);
}
