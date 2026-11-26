using Application.Exceptions;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ATMSystem.Presentation.Filters;

public class UserSessionAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var sessionIdStr = context.HttpContext.Request.Headers["X-Session-Id"].ToString();
        if (!Guid.TryParse(sessionIdStr, out var sessionId))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var authService = context.HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();
        
        try
        {
            var session = await authService.AuthorizeUserAsync(sessionId);
            
            context.HttpContext.Items["Session"] = session; 
        }
        catch (Exception ex) when (ex is UnauthorizedException)
        {
            context.Result = new UnauthorizedResult();
        }
    }
}