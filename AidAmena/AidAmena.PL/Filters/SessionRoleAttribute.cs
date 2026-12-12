using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AidAmena.PL.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class SessionRoleAttribute(string role) : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var currentRole = context.HttpContext.Session.GetString("Auth.Role");
        if (!string.Equals(currentRole, role, StringComparison.OrdinalIgnoreCase))
        {
            var loginAction = string.Equals(role, "Artisan", StringComparison.OrdinalIgnoreCase)
                ? "ArtisanLogin"
                : "CustomerLogin";
            context.Result = new RedirectToActionResult(loginAction, "Auth", null);
            return;
        }

        await next();
    }
}
