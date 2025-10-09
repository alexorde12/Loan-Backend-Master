using Loan_Backend_Services.Interfaces.Auth;
using System.Security.Claims;

namespace Loan_Backend_API.Middlewares
{
    public class UserStatusMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context, IUserService userService)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var usernameClaim = context.User.FindFirst(ClaimTypes.Name)?.Value;
                if (!string.IsNullOrEmpty(usernameClaim))
                {
                    var isUserActive = await userService.IsUserActiveAsync(usernameClaim);

                    if (!isUserActive)
                    {
                        var errorResponse = new
                        {
                            Status = StatusCodes.Status403Forbidden,
                            Title = "Acceso prohibido.",
                            Detail = "Su cuenta está inactiva o ha sido bloqueada. Contacte a soporte."
                        };

                        context.Response.StatusCode = StatusCodes.Status403Forbidden;

                        context.Response.ContentType = "application/json";
                        await context.Response.WriteAsJsonAsync(errorResponse);

                        return;
                    }
                }
            }
            await next(context);
        }
    }
}
