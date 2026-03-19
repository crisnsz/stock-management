using Microsoft.EntityFrameworkCore;
using StockManagement.Application.Products;
using StockManagement.Application.Shared;
using StockManagement.Domain.Entities;
using StockManagement.Domain.Enums;
using StockManagement.Infrastructure.Persistence;

namespace StockManagement.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products").WithTags("Products");

        group.MapGet(string.Empty, async (string? code, string? name, int? supplierId, int? status, AppDbContext dbContext) =>
        {
            var query = dbContext.Products
                .AsNoTracking()
                .Include(x => x.Supplier)
                .Include(x => x.UnitOfMeasure)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(code))
            {
                query = query.Where(x => x.Code.Contains(code));
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(x => x.Name.Contains(name));
            }

            if (supplierId.HasValue)
            {
                query = query.Where(x => x.SupplierId == supplierId.Value);
            }

            if (status.HasValue && Enum.IsDefined(typeof(ProductStatus), status.Value))
            {
                query = query.Where(x => (int)x.Status == status.Value);
            }

            var items = await query
                .OrderBy(x => x.Name)
                .Select(x => new ProductDto(
                    x.Id,
                    x.Code,
                    x.Name,
                    x.SupplierId,
                    x.Supplier.Name,
                    x.UnitOfMeasureId,
                    x.UnitOfMeasure.Name,
                    (int)x.Status,
                    GetProductStatusName(x.Status),
                    x.CreatedAt,
                    x.UpdatedAt))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapGet("/lookup", async (AppDbContext dbContext) =>
        {
            var items = await dbContext.Products
                .AsNoTracking()
                .Where(x => x.Status == ProductStatus.Active)
                .OrderBy(x => x.Name)
                .Select(x => new LookupDto(x.Id, $"{x.Code} - {x.Name}"))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapGet("/statuses", () =>
        {
            var items = new[]
            {
                new ProductStatusDto((int)ProductStatus.Active, nameof(ProductStatus.Active), "Activo"),
                new ProductStatusDto((int)ProductStatus.Disabled, nameof(ProductStatus.Disabled), "Deshabilitado"),
                new ProductStatusDto((int)ProductStatus.Discontinued, nameof(ProductStatus.Discontinued), "Descontinuado")
            };

            return Results.Ok(items);
        });

        group.MapPost(string.Empty, async (UpsertProductRequest request, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            var supplier = await dbContext.Suppliers.FirstOrDefaultAsync(x => x.Id == request.SupplierId);
            if (supplier is null || supplier.Status != SupplierStatus.Active)
            {
                return Results.BadRequest(new { message = "El proveedor debe existir y estar activo." });
            }

            var unit = await dbContext.UnitsOfMeasure.FirstOrDefaultAsync(x => x.Id == request.UnitOfMeasureId && x.IsActive);
            if (unit is null)
            {
                return Results.BadRequest(new { message = "La unidad de medida no es valida." });
            }

            var entity = new Product
            {
                Name = request.Name.Trim(),
                SupplierId = request.SupplierId,
                UnitOfMeasureId = request.UnitOfMeasureId,
                Status = request.Status.HasValue && Enum.IsDefined(typeof(ProductStatus), request.Status.Value)
                    ? (ProductStatus)request.Status.Value
                    : ProductStatus.Active
            };

            dbContext.Products.Add(entity);
            await dbContext.SaveChangesAsync();

            entity.Code = $"{entity.SupplierId}-{entity.Id}";
            await dbContext.SaveChangesAsync();

            await dbContext.Entry(entity).Reference(x => x.Supplier).LoadAsync();
            await dbContext.Entry(entity).Reference(x => x.UnitOfMeasure).LoadAsync();

            return Results.Created($"/api/products/{entity.Id}", ToDto(entity));
        });

        group.MapPut("/{id:int}", async (int id, UpsertProductRequest request, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            var entity = await dbContext.Products
                .Include(x => x.Supplier)
                .Include(x => x.UnitOfMeasure)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
            {
                return Results.NotFound();
            }

            var supplier = await dbContext.Suppliers.FirstOrDefaultAsync(x => x.Id == request.SupplierId);
            if (supplier is null || supplier.Status != SupplierStatus.Active)
            {
                return Results.BadRequest(new { message = "El proveedor debe existir y estar activo." });
            }

            var unit = await dbContext.UnitsOfMeasure.FirstOrDefaultAsync(x => x.Id == request.UnitOfMeasureId && x.IsActive);
            if (unit is null)
            {
                return Results.BadRequest(new { message = "La unidad de medida no es valida." });
            }

            entity.Name = request.Name.Trim();
            entity.SupplierId = request.SupplierId;
            entity.UnitOfMeasureId = request.UnitOfMeasureId;
            entity.Status = request.Status.HasValue && Enum.IsDefined(typeof(ProductStatus), request.Status.Value)
                ? (ProductStatus)request.Status.Value
                : ProductStatus.Active;
            entity.Code = $"{entity.SupplierId}-{entity.Id}";

            await dbContext.SaveChangesAsync();
            await dbContext.Entry(entity).Reference(x => x.Supplier).LoadAsync();
            await dbContext.Entry(entity).Reference(x => x.UnitOfMeasure).LoadAsync();

            return Results.Ok(ToDto(entity));
        });

        group.MapDelete("/{id:int}", async (int id, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            var entity = await dbContext.Products
                .Include(x => x.Supplier)
                .Include(x => x.UnitOfMeasure)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
            {
                return Results.NotFound();
            }

            entity.Status = ProductStatus.Disabled;
            await dbContext.SaveChangesAsync();

            return Results.Ok(ToDto(entity));
        });

        return app;
    }

    private static string GetProductStatusName(ProductStatus status) =>
        status switch
        {
            ProductStatus.Active => "Activo",
            ProductStatus.Disabled => "Deshabilitado",
            _ => "Descontinuado"
        };

    private static ProductDto ToDto(Product product) =>
        new(
            product.Id,
            product.Code,
            product.Name,
            product.SupplierId,
            product.Supplier.Name,
            product.UnitOfMeasureId,
            product.UnitOfMeasure.Name,
            (int)product.Status,
            GetProductStatusName(product.Status),
            product.CreatedAt,
            product.UpdatedAt);
}
