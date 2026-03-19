using Microsoft.EntityFrameworkCore;
using StockManagement.Application.InventoryLots;
using StockManagement.Infrastructure.Persistence;

namespace StockManagement.Api.Endpoints;

public static class InventoryLotEndpoints
{
    public static IEndpointRouteBuilder MapInventoryLotEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/inventory-lots").WithTags("InventoryLots");

        group.MapGet(string.Empty, async (int? productId, string? code, string? lotNumber, DateTime? expirationTo, AppDbContext dbContext) =>
        {
            var query = dbContext.InventoryLots
                .AsNoTracking()
                .Include(x => x.Product)
                .ThenInclude(x => x.Supplier)
                .AsQueryable();

            if (productId.HasValue)
            {
                query = query.Where(x => x.ProductId == productId.Value);
            }

            if (!string.IsNullOrWhiteSpace(code))
            {
                query = query.Where(x => x.Product.Code.Contains(code));
            }

            if (!string.IsNullOrWhiteSpace(lotNumber))
            {
                query = query.Where(x => x.LotNumber.Contains(lotNumber));
            }

            if (expirationTo.HasValue)
            {
                query = query.Where(x => x.ExpirationDate.Date <= expirationTo.Value.Date);
            }

            var items = await query
                .OrderBy(x => x.ExpirationDate)
                .Select(x => new InventoryLotDto(
                    x.Id,
                    x.LotNumber,
                    x.ProductId,
                    x.Product.Code,
                    x.Product.Name,
                    x.SupplierId,
                    x.Product.Supplier.Name,
                    x.QuantityAvailable,
                    x.ProductionDate,
                    x.ExpirationDate,
                    x.CreatedAt))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapGet("/available", async (int productId, AppDbContext dbContext) =>
        {
            var items = await dbContext.InventoryLots
                .AsNoTracking()
                .Where(x => x.ProductId == productId && x.QuantityAvailable > 0)
                .OrderBy(x => x.ExpirationDate)
                .Select(x => new InventoryLotDto(
                    x.Id,
                    x.LotNumber,
                    x.ProductId,
                    x.Product.Code,
                    x.Product.Name,
                    x.SupplierId,
                    x.Supplier.Name,
                    x.QuantityAvailable,
                    x.ProductionDate,
                    x.ExpirationDate,
                    x.CreatedAt))
                .ToListAsync();

            return Results.Ok(items);
        });

        return app;
    }
}
