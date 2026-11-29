using Lexlume.Domain.Enums;
using Lexlume.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Lexlume.Web.Api.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizationAttribute(eSystemRole roleId) : Attribute, IAuthorizationFilter
{
    private readonly eSystemRole _roleId = roleId;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.RequestServices.GetService<IIdentityUser>();

        if (user is null || !user!.IsAuthenticated)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        if (!user!.HasRole(_roleId))
        {
            context.Result = new ForbidResult();
            return;
        }
    }
}