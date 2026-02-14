using SchoolManagementApi.Models.Tenant;

namespace SchoolManagementApi.Repositories.Interfaces;

public interface IClassRepository
{
    Task<List<Class>> GetAllAsync();
    Task<List<Class>> GetByAcademicYearAsync(string academicYearId);
    Task<Class?> GetByIdAsync(string id);
    Task CreateAsync(Class classEntity);
    Task UpdateAsync(Class classEntity);
}
