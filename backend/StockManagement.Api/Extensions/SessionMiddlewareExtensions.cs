using StockManagement.Application.Shared;

namespace StockManagement.Api.Extensions;

public static class SessionMiddlewareExtensions
{
    public static IApplicationBuilder UseSimpleSessionContext(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            var currentSession = context.RequestServices.GetRequiredService<ICurrentSession>();

            if (context.Request.Headers.TryGetValue("X-User-Id", out var userIdValue) &&
                int.TryParse(userIdValue.FirstOrDefault(), out var userId))
            {
                currentSession.UserId = userId;
            }

            if (context.Request.Headers.TryGetValue("X-Username", out var usernameValue))
            {
                currentSession.Username = usernameValue.FirstOrDefault();
            }

            await next();
        });
    }
}
