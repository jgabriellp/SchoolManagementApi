using MongoDB.Driver;
using SchoolManagementApi.Models.Admin;
using SchoolManagementApi.Models.Tenant;

namespace SchoolManagementApi.Infrastructure.MongoDb;

public class MongoDbIndexManager
{
    public async Task CreateAdminIndexesAsync(IMongoDatabase adminDatabase)
    {
        var mappingsCollection = adminDatabase.GetCollection<UserSchoolMapping>("user_school_mappings");
        await mappingsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<UserSchoolMapping>(
                Builders<UserSchoolMapping>.IndexKeys.Ascending(m => m.Email),
                new CreateIndexOptions { Unique = true }));
    }

    public async Task CreateIndexesAsync(IMongoDatabase database)
    {
        // Users
        var usersCollection = database.GetCollection<User>("users");
        await usersCollection.Indexes.CreateManyAsync(new[]
        {
            new CreateIndexModel<User>(
                Builders<User>.IndexKeys.Ascending(u => u.Email),
                new CreateIndexOptions { Unique = true }),
            new CreateIndexModel<User>(
                Builders<User>.IndexKeys.Ascending(u => u.Role))
        });

        // Academic Years
        var academicYearsCollection = database.GetCollection<AcademicYear>("academic_years");
        await academicYearsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<AcademicYear>(
                Builders<AcademicYear>.IndexKeys.Ascending(a => a.Year),
                new CreateIndexOptions { Unique = true }));

        // Curriculum Areas
        var curriculumAreasCollection = database.GetCollection<CurriculumArea>("curriculum_areas");
        await curriculumAreasCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<CurriculumArea>(
                Builders<CurriculumArea>.IndexKeys.Ascending(c => c.DisplayOrder)));

        // Subjects
        var subjectsCollection = database.GetCollection<Subject>("subjects");
        await subjectsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<Subject>(
                Builders<Subject>.IndexKeys.Ascending(s => s.CurriculumAreaId)));

        // Classes
        var classesCollection = database.GetCollection<Class>("classes");
        await classesCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<Class>(
                Builders<Class>.IndexKeys.Ascending(c => c.AcademicYearId)));

        // Attendance Records
        var attendanceCollection = database.GetCollection<AttendanceRecord>("attendance_records");
        await attendanceCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<AttendanceRecord>(
                Builders<AttendanceRecord>.IndexKeys
                    .Ascending(a => a.StudentId)
                    .Ascending(a => a.ClassId)
                    .Ascending(a => a.Month)
                    .Ascending(a => a.Year),
                new CreateIndexOptions { Unique = true }));

        // Grade Records
        var gradeCollection = database.GetCollection<GradeRecord>("grade_records");
        await gradeCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<GradeRecord>(
                Builders<GradeRecord>.IndexKeys
                    .Ascending(g => g.StudentId)
                    .Ascending(g => g.ClassId)
                    .Ascending(g => g.SubjectId)
                    .Ascending(g => g.AcademicYearId),
                new CreateIndexOptions { Unique = true }));

        // Development Reports
        var reportsCollection = database.GetCollection<DevelopmentReport>("development_reports");
        await reportsCollection.Indexes.CreateOneAsync(
            new CreateIndexModel<DevelopmentReport>(
                Builders<DevelopmentReport>.IndexKeys
                    .Ascending(d => d.StudentId)
                    .Ascending(d => d.ClassId)
                    .Ascending(d => d.Bimester)
                    .Ascending(d => d.AcademicYearId),
                new CreateIndexOptions { Unique = true }));
    }
}
