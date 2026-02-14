using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;

namespace SchoolManagementApi.Repositories.Tenant;

public class AttendanceRepository : TenantRepositoryBase<AttendanceRecord>, IAttendanceRepository
{
    public AttendanceRepository(TenantMongoDbFactory factory) : base(factory, "attendance_records") { }

    public async Task<AttendanceRecord?> GetAsync(string studentId, string classId, int month, int year)
        => await Collection.Find(a =>
            a.StudentId == studentId && a.ClassId == classId && a.Month == month && a.Year == year)
            .FirstOrDefaultAsync();

    public async Task<List<AttendanceRecord>> GetByClassMonthAsync(string classId, int month, int year)
        => await Collection.Find(a => a.ClassId == classId && a.Month == month && a.Year == year).ToListAsync();

    public async Task<List<AttendanceRecord>> GetByStudentYearAsync(string studentId, string classId, int year)
        => await Collection.Find(a => a.StudentId == studentId && a.ClassId == classId && a.Year == year).ToListAsync();

    public async Task UpsertAsync(AttendanceRecord record)
    {
        record.UpdatedAt = DateTime.UtcNow;
        var filter = Builders<AttendanceRecord>.Filter.Where(a =>
            a.StudentId == record.StudentId && a.ClassId == record.ClassId &&
            a.Month == record.Month && a.Year == record.Year);

        var options = new ReplaceOptions { IsUpsert = true };
        await Collection.ReplaceOneAsync(filter, record, options);
    }
}
