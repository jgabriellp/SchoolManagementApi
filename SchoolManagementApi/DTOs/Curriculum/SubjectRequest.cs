namespace SchoolManagementApi.DTOs.Curriculum;

public class SubjectRequest
{
    public string Name { get; set; } = string.Empty;
    public string CurriculumAreaId { get; set; } = string.Empty;
    public int AnnualWorkloadHours { get; set; }
    public int DisplayOrder { get; set; }
}
