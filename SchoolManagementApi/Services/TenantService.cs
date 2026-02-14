using SchoolManagementApi.Infrastructure.Auth;

namespace SchoolManagementApi.Services;

public class TenantService
{
    private readonly TenantContext _tenantContext;

    public TenantService(TenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    public string GetCurrentSchoolId()
        => _tenantContext.SchoolId ?? throw new InvalidOperationException("Tenant not resolved.");

    public string GetCurrentDatabaseName()
        => _tenantContext.DatabaseName ?? throw new InvalidOperationException("Tenant not resolved.");
}
