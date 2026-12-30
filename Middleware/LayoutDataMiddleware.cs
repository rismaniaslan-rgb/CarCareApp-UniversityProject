using CarCareApp.Data;
using Microsoft.EntityFrameworkCore;

namespace CarCareApp.Middleware
{
    public class LayoutDataMiddleware
    {
        private readonly RequestDelegate _next;

        public LayoutDataMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext db)
        {
            var user = await db.Users.FirstOrDefaultAsync();
            if (user != null)
            {
                context.Items["UserFullName"] = user.FullName;
                context.Items["UnreadCount"] = await db.Notifications.CountAsync(n => !n.IsRead);
            }

            await _next(context);
        }
    }
}