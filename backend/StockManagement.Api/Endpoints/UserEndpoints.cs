using Microsoft.EntityFrameworkCore;
using StockManagement.Application.Shared;
using StockManagement.Application.Users;
using StockManagement.Domain.Entities;
using StockManagement.Domain.Enums;
using StockManagement.Infrastructure.Persistence;

namespace StockManagement.Api.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users");

        group.MapGet(string.Empty, async (string? username, int? status, AppDbContext dbContext) =>
        {
            var query = dbContext.Users.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(username))
            {
                query = query.Where(x => x.Username.Contains(username));
            }

            if (status.HasValue && Enum.IsDefined(typeof(UserStatus), status.Value))
            {
                query = query.Where(x => (int)x.Status == status.Value);
            }

            var items = await query
                .OrderBy(x => x.Username)
                .Select(x => new UserDto(
                    x.Id,
                    x.Dni,
                    x.Username,
                    x.FirstName,
                    x.LastName,
                    x.FirstName + " " + x.LastName,
                    (int)x.Status,
                    GetUserStatusName(x.Status),
                    x.CreatedAt,
                    x.UpdatedAt))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapGet("/lookup", async (AppDbContext dbContext) =>
        {
            var items = await dbContext.Users
                .AsNoTracking()
                .Where(x => x.Status == UserStatus.Active)
                .OrderBy(x => x.FirstName)
                .Select(x => new LookupDto(x.Id, x.FirstName + " " + x.LastName))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapPost(string.Empty, async (UpsertUserRequest request, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            if (!Enum.IsDefined(typeof(UserStatus), request.Status))
            {
                return Results.BadRequest(new { message = "El estado del usuario no es valido." });
            }

            var usernameExists = await dbContext.Users.AnyAsync(x => x.Username == request.Username);
            if (usernameExists)
            {
                return Results.BadRequest(new { message = "El nombre de usuario debe ser unico." });
            }

            var entity = new User
            {
                Dni = request.Dni.Trim(),
                Username = request.Username.Trim(),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Password = request.Password.Trim(),
                Status = (UserStatus)request.Status
            };

            dbContext.Users.Add(entity);
            await dbContext.SaveChangesAsync();

            return Results.Created($"/api/users/{entity.Id}", ToDto(entity));
        });

        group.MapPut("/{id:int}", async (int id, UpsertUserRequest request, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            var entity = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
            {
                return Results.NotFound();
            }

            var usernameExists = await dbContext.Users.AnyAsync(x => x.Id != id && x.Username == request.Username);
            if (usernameExists)
            {
                return Results.BadRequest(new { message = "El nombre de usuario debe ser unico." });
            }

            entity.Dni = request.Dni.Trim();
            entity.Username = request.Username.Trim();
            entity.FirstName = request.FirstName.Trim();
            entity.LastName = request.LastName.Trim();
            entity.Password = request.Password.Trim();
            entity.Status = (UserStatus)request.Status;

            await dbContext.SaveChangesAsync();

            return Results.Ok(ToDto(entity));
        });

        return app;
    }

    private static string GetUserStatusName(UserStatus status) =>
        status == UserStatus.Active ? "Activo" : "Inactivo";

    private static UserDto ToDto(User user) =>
        new(
            user.Id,
            user.Dni,
            user.Username,
            user.FirstName,
            user.LastName,
            user.FullName,
            (int)user.Status,
            GetUserStatusName(user.Status),
            user.CreatedAt,
            user.UpdatedAt);
}
