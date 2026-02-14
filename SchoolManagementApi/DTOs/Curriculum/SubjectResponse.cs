namespace SchoolManagementApi.DTOs.Curriculum;

public class SubjectResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CurriculumAreaId { get; set; } = string.Empty;
    public string CurriculumAreaName { get; set; } = string.Empty;
    public int AnnualWorkloadHours { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}
