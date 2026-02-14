using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;

namespace SchoolManagementApi.Repositories.Tenant;

public class CurriculumAreaRepository : TenantRepositoryBase<CurriculumArea>, ICurriculumAreaRepository
{
    public CurriculumAreaRepository(TenantMongoDbFactory factory) : base(factory, "curriculum_areas") { }

    public async Task<List<CurriculumArea>> GetAllAsync()
        => await Collection.Find(_ => true).SortBy(a => a.DisplayOrder).ToListAsync();

    public async Task<CurriculumArea?> GetByIdAsync(string id)
        => await Collection.Find(a => a.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(CurriculumArea area)
        => await Collection.InsertOneAsync(area);

    public async Task UpdateAsync(CurriculumArea area)
        => await Collection.ReplaceOneAsync(a => a.Id == area.Id, area);
}
