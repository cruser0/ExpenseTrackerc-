using ExpenseTrackerC_.Contexts;
using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerC_.Auth
{
    /// <summary>
    /// Runs after authentication. If this is the first request from a valid,
    /// authenticated Supabase user, creates the corresponding local User row
    /// just-in-time. Every other feature (families, expenses, etc.) can then
    /// safely assume a User row exists for any authenticated request.
    /// </summary>
    public class UserProvisioningMiddleware
    {
        private readonly RequestDelegate _next;

        public UserProvisioningMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, MainContext db, ICurrentUserService currentUser)
        {
            if (currentUser.IsAuthenticated)
            {
                var exists = await db.Users.AnyAsync(u => u.Id == currentUser.UserId);

                if (!exists)
                {
                    db.Users.Add(new User
                    {
                        Id = currentUser.UserId,
                        Email = currentUser.Email,
                        Name = currentUser.Name,
                    });

                    await db.SaveChangesAsync();
                }
            }

            await _next(context);
        }
    }

    public static class UserProvisioningMiddlewareExtensions
    {
        public static IApplicationBuilder UseUserProvisioning(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<UserProvisioningMiddleware>();
        }
    }
}
