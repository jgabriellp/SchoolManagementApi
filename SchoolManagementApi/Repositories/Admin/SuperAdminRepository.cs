using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Admin;
using SchoolManagementApi.Repositories.Interfaces;

namespace SchoolManagementApi.Repositories.Admin;

public class SuperAdminRepository : ISuperAdminRepository
{
    private readonly IMongoCollection<SuperAdminUser> _collection;

    public SuperAdminRepository(MongoDbContext context)
    {
        _collection = context.SuperAdmins;
    }

    public async Task<SuperAdminUser?> GetByEmailAsync(string email)
        => await _collection.Find(u => u.Email == email).FirstOrDefaultAsync();

    public async Task<SuperAdminUser?> GetByIdAsync(string id)
        => await _collection.Find(u => u.Id == id).FirstOrDefaultAsync();

    public async Task<SuperAdminUser?> GetByRefreshTokenAsync(string refreshToken)
        => await _collection.Find(u => u.RefreshToken == refreshToken).FirstOrDefaultAsync();

    public async Task CreateAsync(SuperAdminUser user)
        => await _collection.InsertOneAsync(user);

    public async Task UpdateRefreshTokenAsync(string id, string? refreshToken, DateTime? expiryTime)
    {
        var update = Builders<SuperAdminUser>.Update
            .Set(u => u.RefreshToken, refreshToken)
            .Set(u => u.RefreshTokenExpiryTime, expiryTime);
        await _collection.UpdateOneAsync(u => u.Id == id, update);
    }
}
