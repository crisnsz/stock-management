using Microsoft.EntityFrameworkCore;
using StockManagement.Application.PaymentTypes;
using StockManagement.Application.Shared;
using StockManagement.Domain.Entities;
using StockManagement.Infrastructure.Persistence;

namespace StockManagement.Api.Endpoints;

public static class PaymentTypeEndpoints
{
    public static IEndpointRouteBuilder MapPaymentTypeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/payment-types").WithTags("PaymentTypes");

        group.MapGet(string.Empty, async (bool? isActive, AppDbContext dbContext) =>
        {
            var query = dbContext.PaymentTypes.AsNoTracking().AsQueryable();

            if (isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == isActive.Value);
            }

            var items = await query
                .OrderBy(x => x.Name)
                .Select(x => new PaymentTypeDto(
                    x.Id,
                    x.Name,
                    x.Code,
                    x.Description,
                    x.IsActive,
                    x.CreatedAt,
                    x.UpdatedAt))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapGet("/lookup", async (AppDbContext dbContext) =>
        {
            var items = await dbContext.PaymentTypes
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => new LookupDto(x.Id, x.Name))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapPost(string.Empty, async (UpsertPaymentTypeRequest request, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            var codeExists = await dbContext.PaymentTypes.AnyAsync(x => x.Code == request.Code);
            if (codeExists)
            {
                return Results.BadRequest(new { message = "El codigo del tipo de pago debe ser unico." });
            }

            var entity = new PaymentType
            {
                Name = request.Name.Trim(),
                Code = request.Code.Trim(),
                Description = request.Description?.Trim(),
                IsActive = request.IsActive
            };

            dbContext.PaymentTypes.Add(entity);
            await dbContext.SaveChangesAsync();

            return Results.Created($"/api/payment-types/{entity.Id}", new PaymentTypeDto(entity.Id, entity.Name, entity.Code, entity.Description, entity.IsActive, entity.CreatedAt, entity.UpdatedAt));
        });

        group.MapPut("/{id:int}", async (int id, UpsertPaymentTypeRequest request, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            var entity = await dbContext.PaymentTypes.FirstOrDefaultAsync(x => x.Id == id);
            if (entity is null)
            {
                return Results.NotFound();
            }

            var codeExists = await dbContext.PaymentTypes.AnyAsync(x => x.Id != id && x.Code == request.Code);
            if (codeExists)
            {
                return Results.BadRequest(new { message = "El codigo del tipo de pago debe ser unico." });
            }

            entity.Name = request.Name.Trim();
            entity.Code = request.Code.Trim();
            entity.Description = request.Description?.Trim();
            entity.IsActive = request.IsActive;

            await dbContext.SaveChangesAsync();

            return Results.Ok(new PaymentTypeDto(entity.Id, entity.Name, entity.Code, entity.Description, entity.IsActive, entity.CreatedAt, entity.UpdatedAt));
        });

        return app;
    }
}

