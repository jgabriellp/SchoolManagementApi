using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;

namespace SchoolManagementApi.Repositories.Tenant;

public class ClassRepository : TenantRepositoryBase<Class>, IClassRepository
{
    public ClassRepository(TenantMongoDbFactory factory) : base(factory, "classes") { }

    public async Task<List<Class>> GetAllAsync()
        => await Collection.Find(_ => true).SortBy(c => c.Name).ToListAsync();

    public async Task<List<Class>> GetByAcademicYearAsync(string academicYearId)
        => await Collection.Find(c => c.AcademicYearId == academicYearId).SortBy(c => c.Name).ToListAsync();

    public async Task<Class?> GetByIdAsync(string id)
        => await Collection.Find(c => c.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Class classEntity)
        => await Collection.InsertOneAsync(classEntity);

    public async Task UpdateAsync(Class classEntity)
    {
        classEntity.UpdatedAt = DateTime.UtcNow;
        await Collection.ReplaceOneAsync(c => c.Id == classEntity.Id, classEntity);
    }
}
