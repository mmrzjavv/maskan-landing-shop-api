using System.Security.Claims;
using Landing.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Landing.Api.Endpoint.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class AuthorizeRolesAttribute : AuthorizeAttribute, IAuthorizationFilter
{
    private readonly UserRole[] _allowedRoles;

    public AuthorizeRolesAttribute(params UserRole[] allowedRoles)
    {
        _allowedRoles = allowedRoles ?? throw new ArgumentNullException(nameof(allowedRoles));
        if (_allowedRoles.Length == 0)
        {
            throw new ArgumentException("At least one role must be specified.", nameof(allowedRoles));
        }
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var roleClaim = context.HttpContext.User.FindFirst(ClaimTypes.Role);
        if (roleClaim == null || !Enum.TryParse<UserRole>(roleClaim.Value, true, out var userRole))
        {
            context.Result = new ForbidResult();
            return;
        }

        if (!_allowedRoles.Contains(userRole))
        {
            context.Result = new ForbidResult();
            return;
        }
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeHumanResourcesAttribute : AuthorizeRolesAttribute
{
    public AuthorizeHumanResourcesAttribute() : base(UserRole.HumanResources)
    {
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeSupportSpecialistAttribute : AuthorizeRolesAttribute
{
    public AuthorizeSupportSpecialistAttribute() : base(UserRole.SupportSpecialist)
    {
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeSupportSupervisorAttribute : AuthorizeRolesAttribute
{
    public AuthorizeSupportSupervisorAttribute() : base(UserRole.SupportSupervisor)
    {
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeSystemAdministratorAttribute : AuthorizeRolesAttribute
{
    public AuthorizeSystemAdministratorAttribute() : base(UserRole.SystemAdministrator)
    {
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizePublicRelationsWriterAttribute : AuthorizeRolesAttribute
{
    public AuthorizePublicRelationsWriterAttribute() : base(UserRole.PublicRelationsWriter)
    {
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeManagementAttribute : AuthorizeRolesAttribute
{
    public AuthorizeManagementAttribute() : base(UserRole.SupportSupervisor, UserRole.SystemAdministrator)
    {
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeAdministrativeAttribute : AuthorizeRolesAttribute
{
    public AuthorizeAdministrativeAttribute() : base(UserRole.HumanResources, UserRole.SystemAdministrator)
    {
    }
}