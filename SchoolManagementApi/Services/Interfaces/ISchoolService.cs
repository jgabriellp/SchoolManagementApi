using SchoolManagementApi.DTOs.School;

namespace SchoolManagementApi.Services.Interfaces;

public interface ISchoolService
{
    Task<List<SchoolResponse>> GetAllAsync();
    Task<SchoolResponse> GetByIdAsync(string id);
    Task<SchoolResponse> CreateAsync(CreateSchoolRequest request);
    Task<SchoolResponse> UpdateAsync(string id, CreateSchoolRequest request);
    Task ToggleActiveAsync(string id);
}
