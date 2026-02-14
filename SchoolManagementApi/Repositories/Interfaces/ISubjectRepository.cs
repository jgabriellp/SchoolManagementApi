using SchoolManagementApi.Models.Tenant;

namespace SchoolManagementApi.Repositories.Interfaces;

public interface ISubjectRepository
{
    Task<List<Subject>> GetAllAsync();
    Task<List<Subject>> GetByCurriculumAreaIdAsync(string curriculumAreaId);
    Task<Subject?> GetByIdAsync(string id);
    Task CreateAsync(Subject subject);
    Task UpdateAsync(Subject subject);
}
