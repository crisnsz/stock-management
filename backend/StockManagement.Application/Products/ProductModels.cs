namespace StockManagement.Application.Products;

public record ProductDto(
    int Id,
    string Code,
    string Name,
    int SupplierId,
    string SupplierName,
    int UnitOfMeasureId,
    string UnitOfMeasureName,
    int Status,
    string StatusName,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record UpsertProductRequest(
    string Name,
    int SupplierId,
    int UnitOfMeasureId,
    int? Status);

public record ProductStatusDto(int Id, string Name, string DisplayName);
