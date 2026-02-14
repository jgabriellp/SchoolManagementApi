namespace SchoolManagementApi.DTOs.Curriculum;

public class CurriculumAreaResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}
