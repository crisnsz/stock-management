using Microsoft.EntityFrameworkCore;
using StockManagement.Application.Auth;
using StockManagement.Domain.Enums;
using StockManagement.Infrastructure.Persistence;

namespace StockManagement.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/login", async (LoginRequest request, AppDbContext dbContext) =>
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest(new { message = "El usuario y la contrasena son obligatorios." });
            }

            var user = await dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Username == request.Username && x.Password == request.Password);

            if (user is null || user.Status != UserStatus.Active)
            {
                return Results.BadRequest(new { message = "Las credenciales no son validas o el usuario esta inactivo." });
            }

            return Results.Ok(new LoginResponse(
                user.Id,
                user.Username,
                user.FullName,
                user.Dni,
                GetUserStatusName(user.Status)));
        });

        return app;
    }

    private static string GetUserStatusName(UserStatus status) =>
        status == UserStatus.Active ? "Activo" : "Inactivo";
}
