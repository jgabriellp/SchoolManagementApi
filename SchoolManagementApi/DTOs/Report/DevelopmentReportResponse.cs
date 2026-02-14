namespace SchoolManagementApi.DTOs.Report;

public class SignatureResponse
{
    public string SignedBy { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime SignedAt { get; set; }
}

public class DevelopmentReportResponse
{
    public string Id { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string ClassId { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string Bimester { get; set; } = string.Empty;
    public string ReportText { get; set; } = string.Empty;
    public List<SignatureResponse> Signatures { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
