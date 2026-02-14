using SchoolManagementApi.DTOs.AcademicYear;

namespace SchoolManagementApi.Services.Interfaces;

public interface IAcademicYearService
{
    Task<List<AcademicYearResponse>> GetAllAsync();
    Task<AcademicYearResponse> GetByIdAsync(string id);
    Task<AcademicYearResponse> CreateAsync(AcademicYearRequest request);
    Task<AcademicYearResponse> UpdateAsync(string id, AcademicYearRequest request);
    Task SetActiveAsync(string id);
}
