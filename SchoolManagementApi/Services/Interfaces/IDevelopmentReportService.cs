using SchoolManagementApi.DTOs.Report;
using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.Services.Interfaces;

public interface IDevelopmentReportService
{
    Task<List<DevelopmentReportResponse>> GetByClassBimesterAsync(string classId, Bimester bimester);
    Task<DevelopmentReportResponse> CreateOrUpdateAsync(string classId, CreateDevelopmentReportRequest request);
    Task<DevelopmentReportResponse> SignReportAsync(string reportId, string signedBy, UserRole role);
}
