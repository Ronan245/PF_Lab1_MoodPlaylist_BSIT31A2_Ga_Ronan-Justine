using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using MoodPlaylistGenerator.Data;

namespace MoodPlaylistGenerator.Middleware
{
    public class ValidateUserMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ValidateUserMiddleware> _logger;

        public ValidateUserMiddleware(RequestDelegate next, ILogger<ValidateUserMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
        {
            // Skip validation for certain paths
            var path = context.Request.Path.Value?.ToLower();
            if (path != null && (path.StartsWith("/account/") || path.StartsWith("/home/") || 
                path.Contains("/css/") || path.Contains("/js/") || path.Contains("/lib/") ||
                path == "/" || path == "/favicon.ico"))
            {
                await _next(context);
                return;
            }

            // If user is authenticated, validate they exist in database
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    var userExists = await dbContext.Users.AnyAsync(u => u.Id == userId);
                    if (!userExists)
                    {
                        _logger.LogWarning("User {UserId} from session not found in database. Signing out.", userId);
                        
                        // Sign out the user and redirect to login
                        await context.SignOutAsync();
                        context.Response.Redirect("/Account/Login");
                        return;
                    }
                }
                else
                {
                    _logger.LogWarning("Invalid user ID claim in session. Signing out.");
                    await context.SignOutAsync();
                    context.Response.Redirect("/Account/Login");
                    return;
                }
            }

            await _next(context);
        }
    }
}