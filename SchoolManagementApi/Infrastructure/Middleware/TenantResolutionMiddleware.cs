using System.Security.Claims;
using MongoDB.Driver;
using SchoolManagementApi.Infrastructure.Auth;
using SchoolManagementApi.Infrastructure.MongoDb;
using SchoolManagementApi.Models.Admin;

namespace SchoolManagementApi.Infrastructure.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly string[] TenantFreePathPrefixes = new[]
    {
        "/api/auth/super-admin",
        "/api/auth/login",
        "/api/schools",
        "/swagger",
        "/health"
    };

    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, TenantContext tenantContext, MongoDbContext adminContext)
    {
        var path = context.Request.Path.Value?.ToLower() ?? "";

        // Skip tenant resolution for tenant-free paths
        if (TenantFreePathPrefixes.Any(p => path.StartsWith(p)))
        {
            await _next(context);
            return;
        }

        // Try to get school_id from JWT claims first
        string? schoolId = context.User.FindFirstValue("school_id");
        string? schoolSlug = context.User.FindFirstValue("school_slug");

        // If no JWT claim, try X-School-Id header (used during login)
        if (string.IsNullOrEmpty(schoolId))
        {
            schoolId = context.Request.Headers["X-School-Id"].FirstOrDefault();
        }

        if (string.IsNullOrEmpty(schoolId))
        {
            await _next(context);
            return;
        }

        // Resolve school from admin database
        var school = await adminContext.Schools
            .Find(s => s.Id == schoolId && s.IsActive)
            .FirstOrDefaultAsync();

        if (school == null)
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsJsonAsync(new { message = "Invalid or inactive school." });
            return;
        }

        tenantContext.SchoolId = school.Id;
        tenantContext.SchoolSlug = school.Slug;
        tenantContext.DatabaseName = school.DatabaseName;

        await _next(context);
    }
}
