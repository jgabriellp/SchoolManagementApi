using SchoolManagementApi.Models.Admin;

namespace SchoolManagementApi.Repositories.Interfaces;

public interface ISchoolRepository
{
    Task<List<School>> GetAllAsync();
    Task<School?> GetByIdAsync(string id);
    Task<School?> GetBySlugAsync(string slug);
    Task CreateAsync(School school);
    Task UpdateAsync(School school);
    Task<bool> ExistsByCnpjAsync(string cnpj);
}
