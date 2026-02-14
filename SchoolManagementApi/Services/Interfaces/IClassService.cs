using SchoolManagementApi.DTOs.Class;

namespace SchoolManagementApi.Services.Interfaces;

public interface IClassService
{
    Task<List<ClassResponse>> GetAllAsync();
    Task<List<ClassResponse>> GetByAcademicYearAsync(string academicYearId);
    Task<ClassResponse> GetByIdAsync(string id);
    Task<ClassResponse> CreateAsync(CreateClassRequest request);
    Task<ClassResponse> AssignTeacherAsync(string classId, AssignTeacherRequest request);
    Task<ClassResponse> RemoveTeacherAssignmentAsync(string classId, string teacherId, string subjectId);
    Task<ClassResponse> EnrollStudentsAsync(string classId, EnrollStudentsRequest request);
    Task<ClassResponse> RemoveStudentAsync(string classId, string studentId);
}
