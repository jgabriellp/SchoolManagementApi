using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;

namespace SchoolManagementApi.Repositories.Tenant;

public class SubjectRepository : TenantRepositoryBase<Subject>, ISubjectRepository
{
    public SubjectRepository(TenantMongoDbFactory factory) : base(factory, "subjects") { }

    public async Task<List<Subject>> GetAllAsync()
        => await Collection.Find(_ => true).SortBy(s => s.DisplayOrder).ToListAsync();

    public async Task<List<Subject>> GetByCurriculumAreaIdAsync(string curriculumAreaId)
        => await Collection.Find(s => s.CurriculumAreaId == curriculumAreaId).SortBy(s => s.DisplayOrder).ToListAsync();

    public async Task<Subject?> GetByIdAsync(string id)
        => await Collection.Find(s => s.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Subject subject)
        => await Collection.InsertOneAsync(subject);

    public async Task UpdateAsync(Subject subject)
        => await Collection.ReplaceOneAsync(s => s.Id == subject.Id, subject);
}
