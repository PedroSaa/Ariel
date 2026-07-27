using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Authorization;

namespace DocFlow.Api.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireMfaAttribute : AuthorizeAttribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        var policy = context.HttpContext.RequestServices.GetService<ISecurityPolicyService>();
        var role = user.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? string.Empty;
        var isAdministrator = string.Equals(role, "Administrador", StringComparison.OrdinalIgnoreCase)
            || string.Equals(role, RoleCodes.Administrador, StringComparison.OrdinalIgnoreCase);

        var requiresMfa = isAdministrator
            ? policy?.IsMfaRequiredForAdministrators() ?? true
            : policy?.IsMfaRequiredForOtherUsers() ?? true;

        if (!requiresMfa)
            return;

        if (!user.HasClaim("mfa_completed", "true"))
        {
            context.Result = new ObjectResult(new { error = "Debe completar la autenticación en dos pasos." })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}
