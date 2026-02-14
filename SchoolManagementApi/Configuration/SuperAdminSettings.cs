namespace SchoolManagementApi.Configuration;

public class SuperAdminSettings
{
    public const string SectionName = "SuperAdmin";

    public string DefaultEmail { get; set; } = string.Empty;
    public string DefaultPassword { get; set; } = string.Empty;
}
