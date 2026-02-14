using SchoolManagementApi.Models.Tenant;

namespace SchoolManagementApi.Repositories.Interfaces;

public interface IGradeRepository
{
    Task<GradeRecord?> GetAsync(string studentId, string classId, string subjectId, string academicYearId);
    Task<List<GradeRecord>> GetByClassSubjectAsync(string classId, string subjectId, string academicYearId);
    Task<List<GradeRecord>> GetByStudentAsync(string studentId, string classId, string academicYearId);
    Task UpsertAsync(GradeRecord record);
}
