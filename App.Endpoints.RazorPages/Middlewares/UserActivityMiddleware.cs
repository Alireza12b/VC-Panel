using App.Domain.Core.Users.Entities;
using Microsoft.AspNetCore.Identity;

namespace App.Endpoints.RazorPages.Middlewares
{
    public class UserActivityMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public UserActivityMiddleware(RequestDelegate next, IServiceScopeFactory serviceScopeFactory)
        {
            _next = next;
            _serviceScopeFactory = serviceScopeFactory;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity.IsAuthenticated)
            {
                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
                    var signInManager = scope.ServiceProvider.GetRequiredService<SignInManager<User>>();

                    var user = await userManager.GetUserAsync(context.User);
                    if (user != null && !user.IsActive)
                    {
                        await signInManager.SignOutAsync();
                        context.Response.Redirect("/login");
                        return;
                    }
                }
            }
            await _next(context);
        }
    }
}
