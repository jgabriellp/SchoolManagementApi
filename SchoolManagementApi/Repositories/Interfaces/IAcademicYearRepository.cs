using SchoolManagementApi.Models.Tenant;

namespace SchoolManagementApi.Repositories.Interfaces;

public interface IAcademicYearRepository
{
    Task<List<AcademicYear>> GetAllAsync();
    Task<AcademicYear?> GetByIdAsync(string id);
    Task<AcademicYear?> GetActiveAsync();
    Task CreateAsync(AcademicYear academicYear);
    Task UpdateAsync(AcademicYear academicYear);
}
