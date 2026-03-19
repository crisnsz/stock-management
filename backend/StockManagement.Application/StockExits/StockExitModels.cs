namespace StockManagement.Application.StockExits;

public record StockExitDto(
    int Id,
    int ProductId,
    string ProductCode,
    string ProductName,
    int InventoryLotId,
    string LotNumber,
    decimal QuantityOut,
    int UnitOfMeasureId,
    string UnitOfMeasureName,
    string CustomerName,
    int PaymentTypeId,
    string PaymentTypeName,
    decimal AmountReceived,
    DateTime ExitDate,
    int ProcessedByUserId,
    string ProcessedByUserName,
    DateTime CreatedAt);

public record CreateStockExitRequest(
    int ProductId,
    int InventoryLotId,
    decimal QuantityOut,
    int UnitOfMeasureId,
    string CustomerName,
    int PaymentTypeId,
    decimal AmountReceived,
    DateTime ExitDate);
