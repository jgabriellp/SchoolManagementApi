using SchoolManagementApi.Models.Enums;
using SchoolManagementApi.Models.Tenant;

namespace SchoolManagementApi.Repositories.Interfaces;

public interface IDevelopmentReportRepository
{
    Task<DevelopmentReport?> GetByIdAsync(string id);
    Task<DevelopmentReport?> GetAsync(string studentId, string classId, string academicYearId, Bimester bimester);
    Task<List<DevelopmentReport>> GetByClassBimesterAsync(string classId, string academicYearId, Bimester bimester);
    Task CreateAsync(DevelopmentReport report);
    Task UpdateAsync(DevelopmentReport report);
}
