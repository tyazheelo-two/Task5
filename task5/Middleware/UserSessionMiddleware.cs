using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using task5.Services;

namespace task5.Middleware
{
    public class UserSessionMiddleware : IMiddleware
    {
        private readonly IUserSessionService _userSessionService;

        public UserSessionMiddleware(IUserSessionService userSessionService)
        {
            _userSessionService = userSessionService;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            var path = context.Request.Path;

            if (path.Equals("/login", StringComparison.OrdinalIgnoreCase) ||
                path.Equals("/register", StringComparison.OrdinalIgnoreCase))
            {
                await next(context);
                return;
            }

            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userIdValue = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!Guid.TryParse(userIdValue, out var userId) ||
                    !await _userSessionService.IsUserActiveAsync(userId))
                {
                    await context.SignOutAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme);

                    context.Response.Redirect("/login");
                    return;
                }
            }

            await next(context);
        }
    }
}
