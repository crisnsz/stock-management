using Microsoft.EntityFrameworkCore;
using StockManagement.Application.Shared;
using StockManagement.Application.Suppliers;
using StockManagement.Domain.Entities;
using StockManagement.Domain.Enums;
using StockManagement.Infrastructure.Persistence;

namespace StockManagement.Api.Endpoints;

public static class SupplierEndpoints
{
    public static IEndpointRouteBuilder MapSupplierEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/suppliers").WithTags("Suppliers");

        group.MapGet(string.Empty, async (string? name, int? status, AppDbContext dbContext) =>
        {
            var query = dbContext.Suppliers.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(x => x.Name.Contains(name));
            }

            if (status.HasValue && Enum.IsDefined(typeof(SupplierStatus), status.Value))
            {
                query = query.Where(x => (int)x.Status == status.Value);
            }

            var items = await query
                .OrderBy(x => x.Name)
                .Select(x => new SupplierDto(
                    x.Id,
                    x.Name,
                    x.Code,
                    x.ContactName,
                    x.Phone,
                    x.Email,
                    (int)x.Status,
                    GetSupplierStatusName(x.Status),
                    x.CreatedAt,
                    x.CreatedByUserId,
                    x.UpdatedAt,
                    x.UpdatedByUserId))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapGet("/lookup", async (AppDbContext dbContext) =>
        {
            var items = await dbContext.Suppliers
                .AsNoTracking()
                .Where(x => x.Status == SupplierStatus.Active)
                .OrderBy(x => x.Name)
                .Select(x => new LookupDto(x.Id, x.Name))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapPost(string.Empty, async (UpsertSupplierRequest request, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            if (!Enum.IsDefined(typeof(SupplierStatus), request.Status))
            {
                return Results.BadRequest(new { message = "El estado del proveedor no es valido." });
            }

            var codeExists = await dbContext.Suppliers.AnyAsync(x => x.Code == request.Code);
            if (codeExists)
            {
                return Results.BadRequest(new { message = "El codigo del proveedor debe ser unico." });
            }

            var supplier = new Supplier
            {
                Name = request.Name.Trim(),
                Code = request.Code.Trim(),
                ContactName = request.ContactName?.Trim(),
                Phone = request.Phone?.Trim(),
                Email = request.Email?.Trim(),
                Status = (SupplierStatus)request.Status
            };

            dbContext.Suppliers.Add(supplier);
            await dbContext.SaveChangesAsync();

            return Results.Created($"/api/suppliers/{supplier.Id}", ToDto(supplier));
        });

        group.MapPut("/{id:int}", async (int id, UpsertSupplierRequest request, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            var supplier = await dbContext.Suppliers.FirstOrDefaultAsync(x => x.Id == id);
            if (supplier is null)
            {
                return Results.NotFound();
            }

            var codeExists = await dbContext.Suppliers.AnyAsync(x => x.Id != id && x.Code == request.Code);
            if (codeExists)
            {
                return Results.BadRequest(new { message = "El codigo del proveedor debe ser unico." });
            }

            supplier.Name = request.Name.Trim();
            supplier.Code = request.Code.Trim();
            supplier.ContactName = request.ContactName?.Trim();
            supplier.Phone = request.Phone?.Trim();
            supplier.Email = request.Email?.Trim();
            supplier.Status = (SupplierStatus)request.Status;

            await dbContext.SaveChangesAsync();

            return Results.Ok(ToDto(supplier));
        });

        return app;
    }

    private static string GetSupplierStatusName(SupplierStatus status) =>
        status == SupplierStatus.Active ? "Activo" : "Inactivo";

    private static SupplierDto ToDto(Supplier supplier) =>
        new(
            supplier.Id,
            supplier.Name,
            supplier.Code,
            supplier.ContactName,
            supplier.Phone,
            supplier.Email,
            (int)supplier.Status,
            GetSupplierStatusName(supplier.Status),
            supplier.CreatedAt,
            supplier.CreatedByUserId,
            supplier.UpdatedAt,
            supplier.UpdatedByUserId);
}
