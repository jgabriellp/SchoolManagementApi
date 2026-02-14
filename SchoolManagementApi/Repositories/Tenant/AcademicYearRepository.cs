using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;

namespace SchoolManagementApi.Repositories.Tenant;

public class AcademicYearRepository : TenantRepositoryBase<AcademicYear>, IAcademicYearRepository
{
    public AcademicYearRepository(TenantMongoDbFactory factory) : base(factory, "academic_years") { }

    public async Task<List<AcademicYear>> GetAllAsync()
        => await Collection.Find(_ => true).SortByDescending(a => a.Year).ToListAsync();

    public async Task<AcademicYear?> GetByIdAsync(string id)
        => await Collection.Find(a => a.Id == id).FirstOrDefaultAsync();

    public async Task<AcademicYear?> GetActiveAsync()
        => await Collection.Find(a => a.IsActive).FirstOrDefaultAsync();

    public async Task CreateAsync(AcademicYear academicYear)
        => await Collection.InsertOneAsync(academicYear);

    public async Task UpdateAsync(AcademicYear academicYear)
        => await Collection.ReplaceOneAsync(a => a.Id == academicYear.Id, academicYear);
}
