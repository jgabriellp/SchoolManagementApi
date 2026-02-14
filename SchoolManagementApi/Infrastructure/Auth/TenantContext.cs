namespace SchoolManagementApi.Infrastructure.Auth;

public class TenantContext
{
    public string? SchoolId { get; set; }
    public string? SchoolSlug { get; set; }
    public string? DatabaseName { get; set; }
}
