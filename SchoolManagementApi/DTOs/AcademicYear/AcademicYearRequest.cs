namespace SchoolManagementApi.DTOs.AcademicYear;

public class AcademicYearRequest
{
    public int Year { get; set; }
    public int TotalSchoolDays { get; set; } = 200;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
