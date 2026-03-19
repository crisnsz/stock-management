using Microsoft.EntityFrameworkCore;
using StockManagement.Application.Shared;
using StockManagement.Application.StockExits;
using StockManagement.Domain.Entities;
using StockManagement.Domain.Enums;
using StockManagement.Infrastructure.Persistence;

namespace StockManagement.Api.Endpoints;

public static class StockExitEndpoints
{
    public static IEndpointRouteBuilder MapStockExitEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/stock-exits").WithTags("StockExits");

        group.MapGet(string.Empty, async (DateTime? from, DateTime? to, int? productId, int? paymentTypeId, AppDbContext dbContext) =>
        {
            var query = dbContext.StockExits
                .AsNoTracking()
                .Include(x => x.Product)
                .Include(x => x.InventoryLot)
                .Include(x => x.UnitOfMeasure)
                .Include(x => x.PaymentType)
                .Include(x => x.ProcessedByUser)
                .AsQueryable();

            if (from.HasValue)
            {
                query = query.Where(x => x.ExitDate >= from.Value.Date);
            }

            if (to.HasValue)
            {
                query = query.Where(x => x.ExitDate <= to.Value.Date.AddDays(1).AddTicks(-1));
            }

            if (productId.HasValue)
            {
                query = query.Where(x => x.ProductId == productId.Value);
            }

            if (paymentTypeId.HasValue)
            {
                query = query.Where(x => x.PaymentTypeId == paymentTypeId.Value);
            }

            var items = await query
                .OrderByDescending(x => x.ExitDate)
                .Select(x => new StockExitDto(
                    x.Id,
                    x.ProductId,
                    x.Product.Code,
                    x.Product.Name,
                    x.InventoryLotId,
                    x.InventoryLot.LotNumber,
                    x.QuantityOut,
                    x.UnitOfMeasureId,
                    x.UnitOfMeasure.Name,
                    x.CustomerName,
                    x.PaymentTypeId,
                    x.PaymentType.Name,
                    x.AmountReceived,
                    x.ExitDate,
                    x.ProcessedByUserId,
                    x.ProcessedByUser.FirstName + " " + x.ProcessedByUser.LastName,
                    x.CreatedAt))
                .ToListAsync();

            return Results.Ok(items);
        });

        group.MapPost(string.Empty, async (CreateStockExitRequest request, ICurrentSession currentSession, AppDbContext dbContext) =>
        {
            if (currentSession.UserId is null)
            {
                return Results.BadRequest(new { message = "No hay una sesion activa." });
            }

            if (request.QuantityOut <= 0)
            {
                return Results.BadRequest(new { message = "La cantidad de salida debe ser mayor que cero." });
            }

            if (request.AmountReceived <= 0)
            {
                return Results.BadRequest(new { message = "El monto recibido es obligatorio." });
            }

            var product = await dbContext.Products.FirstOrDefaultAsync(x => x.Id == request.ProductId);
            if (product is null)
            {
                return Results.BadRequest(new { message = "El producto no existe." });
            }

            var lot = await dbContext.InventoryLots.FirstOrDefaultAsync(x => x.Id == request.InventoryLotId && x.ProductId == request.ProductId);
            if (lot is null)
            {
                return Results.BadRequest(new { message = "El lote seleccionado no es valido." });
            }

            if (lot.QuantityAvailable < request.QuantityOut)
            {
                return Results.BadRequest(new { message = "La cantidad de salida no puede exceder el stock disponible." });
            }

            var resolvedUnitOfMeasureId = product.UnitOfMeasureId;
            var unit = await dbContext.UnitsOfMeasure.FirstOrDefaultAsync(x => x.Id == resolvedUnitOfMeasureId && x.IsActive);
            if (unit is null)
            {
                return Results.BadRequest(new { message = "La unidad de medida no es valida." });
            }

            var paymentType = await dbContext.PaymentTypes.FirstOrDefaultAsync(x => x.Id == request.PaymentTypeId && x.IsActive);
            if (paymentType is null)
            {
                return Results.BadRequest(new { message = "El tipo de pago no es valido." });
            }

            var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == currentSession.UserId && x.Status == UserStatus.Active);
            if (user is null)
            {
                return Results.BadRequest(new { message = "No se encontro un usuario activo." });
            }

            lot.QuantityAvailable -= request.QuantityOut;

            var stockExit = new StockExit
            {
                ProductId = request.ProductId,
                InventoryLotId = request.InventoryLotId,
                QuantityOut = request.QuantityOut,
                UnitOfMeasureId = resolvedUnitOfMeasureId,
                CustomerName = request.CustomerName.Trim(),
                PaymentTypeId = request.PaymentTypeId,
                AmountReceived = request.AmountReceived,
                ExitDate = request.ExitDate == default ? DateTime.UtcNow : request.ExitDate,
                ProcessedByUserId = user.Id
            };

            dbContext.StockExits.Add(stockExit);
            await dbContext.SaveChangesAsync();

            await dbContext.Entry(stockExit).Reference(x => x.Product).LoadAsync();
            await dbContext.Entry(stockExit).Reference(x => x.InventoryLot).LoadAsync();
            await dbContext.Entry(stockExit).Reference(x => x.UnitOfMeasure).LoadAsync();
            await dbContext.Entry(stockExit).Reference(x => x.PaymentType).LoadAsync();
            await dbContext.Entry(stockExit).Reference(x => x.ProcessedByUser).LoadAsync();

            return Results.Created($"/api/stock-exits/{stockExit.Id}", ToDto(stockExit));
        });

        return app;
    }

    private static StockExitDto ToDto(StockExit stockExit) =>
        new(
            stockExit.Id,
            stockExit.ProductId,
            stockExit.Product.Code,
            stockExit.Product.Name,
            stockExit.InventoryLotId,
            stockExit.InventoryLot.LotNumber,
            stockExit.QuantityOut,
            stockExit.UnitOfMeasureId,
            stockExit.UnitOfMeasure.Name,
            stockExit.CustomerName,
            stockExit.PaymentTypeId,
            stockExit.PaymentType.Name,
            stockExit.AmountReceived,
            stockExit.ExitDate,
            stockExit.ProcessedByUserId,
            stockExit.ProcessedByUser.FullName,
            stockExit.CreatedAt);
}
