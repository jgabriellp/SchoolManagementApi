using SchoolManagementApi.Models.Tenant;

namespace SchoolManagementApi.Repositories.Interfaces;

public interface ICurriculumAreaRepository
{
    Task<List<CurriculumArea>> GetAllAsync();
    Task<CurriculumArea?> GetByIdAsync(string id);
    Task CreateAsync(CurriculumArea area);
    Task UpdateAsync(CurriculumArea area);
}
