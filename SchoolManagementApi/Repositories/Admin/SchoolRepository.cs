using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Admin;
using SchoolManagementApi.Repositories.Interfaces;

namespace SchoolManagementApi.Repositories.Admin;

public class SchoolRepository : ISchoolRepository
{
    private readonly IMongoCollection<School> _collection;

    public SchoolRepository(MongoDbContext context)
    {
        _collection = context.Schools;
    }

    public async Task<List<School>> GetAllAsync()
        => await _collection.Find(_ => true).ToListAsync();

    public async Task<School?> GetByIdAsync(string id)
        => await _collection.Find(s => s.Id == id).FirstOrDefaultAsync();

    public async Task<School?> GetBySlugAsync(string slug)
        => await _collection.Find(s => s.Slug == slug).FirstOrDefaultAsync();

    public async Task CreateAsync(School school)
        => await _collection.InsertOneAsync(school);

    public async Task UpdateAsync(School school)
    {
        school.UpdatedAt = DateTime.UtcNow;
        await _collection.ReplaceOneAsync(s => s.Id == school.Id, school);
    }

    public async Task<bool> ExistsByCnpjAsync(string cnpj)
        => await _collection.Find(s => s.Cnpj == cnpj).AnyAsync();
}
