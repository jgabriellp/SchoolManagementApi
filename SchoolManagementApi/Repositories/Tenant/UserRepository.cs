using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;

namespace SchoolManagementApi.Repositories.Tenant;

public class UserRepository : TenantRepositoryBase<User>, IUserRepository
{
    public UserRepository(TenantMongoDbFactory factory) : base(factory, "users") { }

    public async Task<List<User>> GetAllAsync()
        => await Collection.Find(_ => true).SortBy(u => u.FullName).ToListAsync();

    public async Task<List<User>> GetByRoleAsync(UserRole role)
        => await Collection.Find(u => u.Role == role).SortBy(u => u.FullName).ToListAsync();

    public async Task<List<User>> GetByIdsAsync(List<string> ids)
        => await Collection.Find(u => ids.Contains(u.Id)).SortBy(u => u.FullName).ToListAsync();

    public async Task<User?> GetByIdAsync(string id)
        => await Collection.Find(u => u.Id == id).FirstOrDefaultAsync();

    public async Task<User?> GetByEmailAsync(string email)
        => await Collection.Find(u => u.Email == email).FirstOrDefaultAsync();

    public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        => await Collection.Find(u => u.RefreshToken == refreshToken).FirstOrDefaultAsync();

    public async Task CreateAsync(User user)
        => await Collection.InsertOneAsync(user);

    public async Task UpdateAsync(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        await Collection.ReplaceOneAsync(u => u.Id == user.Id, user);
    }

    public async Task UpdateRefreshTokenAsync(string id, string? refreshToken, DateTime? expiryTime)
    {
        var update = Builders<User>.Update
            .Set(u => u.RefreshToken, refreshToken)
            .Set(u => u.RefreshTokenExpiryTime, expiryTime)
            .Set(u => u.UpdatedAt, DateTime.UtcNow);
        await Collection.UpdateOneAsync(u => u.Id == id, update);
    }

    public async Task<bool> ExistsByEmailAsync(string email)
        => await Collection.Find(u => u.Email == email).AnyAsync();
}
