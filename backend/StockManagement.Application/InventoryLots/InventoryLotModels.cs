namespace StockManagement.Application.InventoryLots;

public record InventoryLotDto(
    int Id,
    string LotNumber,
    int ProductId,
    string ProductCode,
    string ProductName,
    int SupplierId,
    string SupplierName,
    decimal QuantityAvailable,
    DateTime ProductionDate,
    DateTime ExpirationDate,
    DateTime CreatedAt);
