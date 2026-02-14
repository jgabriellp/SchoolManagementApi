using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;

namespace SchoolManagementApi.Repositories.Tenant;

public class DevelopmentReportRepository : TenantRepositoryBase<DevelopmentReport>, IDevelopmentReportRepository
{
    public DevelopmentReportRepository(TenantMongoDbFactory factory) : base(factory, "development_reports") { }

    public async Task<DevelopmentReport?> GetByIdAsync(string id)
        => await Collection.Find(r => r.Id == id).FirstOrDefaultAsync();

    public async Task<DevelopmentReport?> GetAsync(string studentId, string classId, string academicYearId, Bimester bimester)
        => await Collection.Find(r =>
            r.StudentId == studentId && r.ClassId == classId &&
            r.AcademicYearId == academicYearId && r.Bimester == bimester)
            .FirstOrDefaultAsync();

    public async Task<List<DevelopmentReport>> GetByClassBimesterAsync(string classId, string academicYearId, Bimester bimester)
        => await Collection.Find(r =>
            r.ClassId == classId && r.AcademicYearId == academicYearId && r.Bimester == bimester)
            .ToListAsync();

    public async Task CreateAsync(DevelopmentReport report)
        => await Collection.InsertOneAsync(report);

    public async Task UpdateAsync(DevelopmentReport report)
    {
        report.UpdatedAt = DateTime.UtcNow;
        await Collection.ReplaceOneAsync(r => r.Id == report.Id, report);
    }
}
