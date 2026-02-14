using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;

namespace SchoolManagementApi.Repositories.Tenant;

public class GradeRepository : TenantRepositoryBase<GradeRecord>, IGradeRepository
{
    public GradeRepository(TenantMongoDbFactory factory) : base(factory, "grade_records") { }

    public async Task<GradeRecord?> GetAsync(string studentId, string classId, string subjectId, string academicYearId)
        => await Collection.Find(g =>
            g.StudentId == studentId && g.ClassId == classId &&
            g.SubjectId == subjectId && g.AcademicYearId == academicYearId)
            .FirstOrDefaultAsync();

    public async Task<List<GradeRecord>> GetByClassSubjectAsync(string classId, string subjectId, string academicYearId)
        => await Collection.Find(g =>
            g.ClassId == classId && g.SubjectId == subjectId && g.AcademicYearId == academicYearId)
            .ToListAsync();

    public async Task<List<GradeRecord>> GetByStudentAsync(string studentId, string classId, string academicYearId)
        => await Collection.Find(g =>
            g.StudentId == studentId && g.ClassId == classId && g.AcademicYearId == academicYearId)
            .ToListAsync();

    public async Task UpsertAsync(GradeRecord record)
    {
        record.UpdatedAt = DateTime.UtcNow;
        var filter = Builders<GradeRecord>.Filter.Where(g =>
            g.StudentId == record.StudentId && g.ClassId == record.ClassId &&
            g.SubjectId == record.SubjectId && g.AcademicYearId == record.AcademicYearId);

        var options = new ReplaceOptions { IsUpsert = true };
        await Collection.ReplaceOneAsync(filter, record, options);
    }
}
