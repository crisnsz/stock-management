namespace StockManagement.Application.StockEntries;

public record StockEntryDto(
    int Id,
    int ProductId,
    string ProductCode,
    string ProductName,
    int InventoryLotId,
    string LotNumber,
    decimal QuantityReceived,
    int UnitOfMeasureId,
    string UnitOfMeasureName,
    int EnteredByUserId,
    string EnteredByUserName,
    int SupplierId,
    string SupplierName,
    string? SupplierContactPerson,
    DateTime EntryDate,
    DateTime ProductionDate,
    DateTime ExpirationDate,
    DateTime CreatedAt);

public record CreateStockEntryRequest(
    string ProductCode,
    decimal QuantityReceived,
    int UnitOfMeasureId,
    int SupplierId,
    string? SupplierContactPerson,
    DateTime EntryDate,
    DateTime ProductionDate,
    DateTime ExpirationDate,
    string? LotNumber);
