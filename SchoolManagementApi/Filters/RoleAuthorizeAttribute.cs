using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class RoleAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    private readonly UserRole[] _roles;

    public RoleAuthorizeAttribute(params UserRole[] roles)
    {
        _roles = roles;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;
        if (!user.Identity?.IsAuthenticated ?? true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var roleClaim = user.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        if (roleClaim == null)
        {
            context.Result = new ForbidResult();
            return;
        }

        // SuperAdmin has access to all endpoints
        if (roleClaim == UserRole.SuperAdmin.ToString())
            return;

        if (!_roles.Any(r => r.ToString() == roleClaim))
        {
            context.Result = new ForbidResult();
        }
    }
}
