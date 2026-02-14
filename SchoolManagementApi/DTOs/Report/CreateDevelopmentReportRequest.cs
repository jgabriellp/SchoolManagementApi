using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.DTOs.Report;

public class CreateDevelopmentReportRequest
{
    public string StudentId { get; set; } = string.Empty;
    public Bimester Bimester { get; set; }
    public string ReportText { get; set; } = string.Empty;
}
