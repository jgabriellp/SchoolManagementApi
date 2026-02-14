using SchoolManagementApi.DTOs.Curriculum;

namespace SchoolManagementApi.Services.Interfaces;

public interface ICurriculumService
{
    Task<List<CurriculumAreaResponse>> GetAllAreasAsync();
    Task<CurriculumAreaResponse> CreateAreaAsync(CurriculumAreaRequest request);
    Task<CurriculumAreaResponse> UpdateAreaAsync(string id, CurriculumAreaRequest request);

    Task<List<SubjectResponse>> GetAllSubjectsAsync();
    Task<List<SubjectResponse>> GetSubjectsByAreaAsync(string curriculumAreaId);
    Task<SubjectResponse> CreateSubjectAsync(SubjectRequest request);
    Task<SubjectResponse> UpdateSubjectAsync(string id, SubjectRequest request);
}
