using Microsoft.EntityFrameworkCore;
using StockManagement.Application.Shared;
using StockManagement.Application.StockEntries;
using StockManagement.Domain.Entities;
using StockManagement.Domain.Enums;
using StockManagement.Infrastructure.Persistence;

namespace StockManagement.Api.Endpoints;

public static class StockEntryEndpoints
{
    public static IEndpointRouteBuilder MapStockEntryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/stock-entries").WithTags("StockEntries");

        group.MapGet(string.Empty, async (DateTime? from, DateTime? to, int? productId, int? supplierId, AppDbContext dbContext) =>
        {
            var query = dbContext.StockEntries
                .AsNoTracking()
                .Include(x => x.Product)
                .Include(x => x.InventoryLot)
                .Include(x => x.Supplier)
                .Include(x => x.UnitOfMeasure)
                .Include(x => x.EnteredByUser)
                .AsQueryable();

            if (from.HasValue)
            {
                query = query.Where(x => x.EntryDate >= from.Value.Date);
            }

            if (to.HasValue)
            {
                query = query.Where(x => x.EntryDate <= to.Value.Date.AddDays(1).AddTicks(-1));
            }

            if (productId.HasValue)
            {
                query = query.Where(x => x.ProductId == productId.Value);
            }

            if (supplierId.HasValue)
            {
                query = query.Where(x => x.SupplierId == supplierId.Value);
            }

            var items = await query
                .OrderByDescending(x => x.EntryDate)
                .Select(x => new StockEntryDto(
                    x.Id,
                    x.ProductId,
                    x.Product.Code,
                    x.Product.Name,
                    x.InventoryLotId,
                    x.InventoryLot.LotNumber,
                    x.QuantityReceived,
                    x.UnitOfMeasureId,
                    x.UnitOfMeasure.Name,
                    x.EnteredByUserId,
                    x.EnteredByUser.FirstName + " " + x.EnteredByUser.LastName,
                    x.SupplierId,
                    x.Supplier.Name,
                    x.SupplierContactPerson,
                    x.EntryDate,
                    x.ProductionDate,
                    x.ExpirationDate,
                    x.CreatedAt))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapPost(string.Empty, async (CreateStockEntryRequest request, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            if (request.QuantityReceived <= 0)
            {
                return Results.BadRequest(new { message = "La cantidad recibida debe ser mayor que cero." });
            }

            if (request.ExpirationDate.Date < request.ProductionDate.Date)
            {
                return Results.BadRequest(new { message = "La fecha de vencimiento no puede ser anterior a la fecha de produccion." });
            }

            var product = await dbContext.Products
                .Include(x => x.Supplier)
                .FirstOrDefaultAsync(x => x.Code == request.ProductCode);

            if (product is null)
            {
                return Results.BadRequest(new { message = "El producto no existe." });
            }

            if (product.SupplierId != request.SupplierId || product.Supplier.Status != SupplierStatus.Active)
            {
                return Results.BadRequest(new { message = "El proveedor debe coincidir con el proveedor del producto y estar activo." });
            }

            var unit = await dbContext.UnitsOfMeasure.FirstOrDefaultAsync(x => x.Id == request.UnitOfMeasureId && x.IsActive);
            if (unit is null)
            {
                return Results.BadRequest(new { message = "La unidad de medida no es valida." });
            }

            var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == currentSession.UserId && x.Status == UserStatus.Active);
            if (user is null)
            {
                return Results.BadRequest(new { message = "No se encontro un usuario activo." });
            }

            var lotNumber = string.IsNullOrWhiteSpace(request.LotNumber)
                ? $"LOT-{product.Id}-{DateTime.UtcNow:yyyyMMddHHmmss}"
                : request.LotNumber.Trim();

            var inventoryLot = new InventoryLot
            {
                LotNumber = lotNumber,
                ProductId = product.Id,
                SupplierId = request.SupplierId,
                QuantityAvailable = request.QuantityReceived,
                ProductionDate = request.ProductionDate.Date,
                ExpirationDate = request.ExpirationDate.Date
            };

            dbContext.InventoryLots.Add(inventoryLot);
            await dbContext.SaveChangesAsync();

            var stockEntry = new StockEntry
            {
                ProductId = product.Id,
                InventoryLotId = inventoryLot.Id,
                QuantityReceived = request.QuantityReceived,
                UnitOfMeasureId = request.UnitOfMeasureId,
                EnteredByUserId = user.Id,
                SupplierId = request.SupplierId,
                SupplierContactPerson = string.IsNullOrWhiteSpace(request.SupplierContactPerson)
                    ? product.Supplier.ContactName
                    : request.SupplierContactPerson.Trim(),
                EntryDate = request.EntryDate == default ? DateTime.UtcNow : request.EntryDate,
                ProductionDate = request.ProductionDate.Date,
                ExpirationDate = request.ExpirationDate.Date
            };

            dbContext.StockEntries.Add(stockEntry);
            await dbContext.SaveChangesAsync();

            await dbContext.Entry(stockEntry).Reference(x => x.Product).LoadAsync();
            await dbContext.Entry(stockEntry).Reference(x => x.InventoryLot).LoadAsync();
            await dbContext.Entry(stockEntry).Reference(x => x.Supplier).LoadAsync();
            await dbContext.Entry(stockEntry).Reference(x => x.UnitOfMeasure).LoadAsync();
            await dbContext.Entry(stockEntry).Reference(x => x.EnteredByUser).LoadAsync();

            return Results.Created($"/api/stock-entries/{stockEntry.Id}", ToDto(stockEntry));
        });

        return app;
    }

    private static StockEntryDto ToDto(StockEntry entry) =>
        new(
            entry.Id,
            entry.ProductId,
            entry.Product.Code,
            entry.Product.Name,
            entry.InventoryLotId,
            entry.InventoryLot.LotNumber,
            entry.QuantityReceived,
            entry.UnitOfMeasureId,
            entry.UnitOfMeasure.Name,
            entry.EnteredByUserId,
            entry.EnteredByUser.FullName,
            entry.SupplierId,
            entry.Supplier.Name,
            entry.SupplierContactPerson,
            entry.EntryDate,
            entry.ProductionDate,
            entry.ExpirationDate,
            entry.CreatedAt);
}

