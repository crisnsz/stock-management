using Microsoft.EntityFrameworkCore;
using StockManagement.Application.Dashboard;
using StockManagement.Domain.Enums;
using StockManagement.Infrastructure.Persistence;

namespace StockManagement.Api.Endpoints;

public static class DashboardEndpoints
{
    public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/dashboard").WithTags("Dashboard");

        group.MapGet("/summary", async (AppDbContext dbContext) =>
        {
            var latestEntries = await dbContext.StockEntries
                .AsNoTracking()
                .Include(x => x.Product)
                .Include(x => x.InventoryLot)
                .Include(x => x.EnteredByUser)
                .OrderByDescending(x => x.EntryDate)
                .Take(5)
                .Select(x => new DashboardMovementDto(
                    x.Id,
                    x.Product.Code,
                    x.Product.Name,
                    x.InventoryLot.LotNumber,
                    x.QuantityReceived,
                    x.EntryDate,
                    x.EnteredByUser.FirstName + " " + x.EnteredByUser.LastName,
                    x.SupplierContactPerson ?? x.Product.Supplier.Name))
                .ToListAsync();

            var latestExits = await dbContext.StockExits
                .AsNoTracking()
                .Include(x => x.Product)
                .Include(x => x.InventoryLot)
                .Include(x => x.ProcessedByUser)
                .OrderByDescending(x => x.ExitDate)
                .Take(5)
                .Select(x => new DashboardMovementDto(
                    x.Id,
                    x.Product.Code,
                    x.Product.Name,
                    x.InventoryLot.LotNumber,
                    x.QuantityOut,
                    x.ExitDate,
                    x.ProcessedByUser.FirstName + " " + x.ProcessedByUser.LastName,
                    x.CustomerName))
                .ToListAsync();

            var totalAvailableStock = await dbContext.InventoryLots.SumAsync(x => (decimal?)x.QuantityAvailable) ?? 0;

            var summary = new DashboardSummaryDto(
                await dbContext.Products.CountAsync(),
                await dbContext.Suppliers.CountAsync(),
                await dbContext.InventoryLots.CountAsync(),
                totalAvailableStock,
                await dbContext.Products.CountAsync(x => x.Status == ProductStatus.Active),
                await dbContext.Products.CountAsync(x => x.Status == ProductStatus.Disabled),
                await dbContext.Products.CountAsync(x => x.Status == ProductStatus.Discontinued),
                latestEntries,
                latestExits);

            return Results.Ok(summary);
        });

        return app;
    }
}
