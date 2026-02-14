namespace SchoolManagementApi.DTOs.AcademicYear;

public class AcademicYearResponse
{
    public string Id { get; set; } = string.Empty;
    public int Year { get; set; }
    public int TotalSchoolDays { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
}
