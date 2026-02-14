using SchoolManagementApi.DTOs.Grade;

namespace SchoolManagementApi.Services.Interfaces;

public interface IGradeService
{
    Task<GradeSheetResponse> GetGradeSheetAsync(string classId, string subjectId);
    Task RecordGradesAsync(string classId, string subjectId, RecordGradeRequest request);
}
