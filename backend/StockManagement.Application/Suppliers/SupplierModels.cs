namespace StockManagement.Application.Suppliers;

public record SupplierDto(
    int Id,
    string Name,
    string Code,
    string? ContactName,
    string? Phone,
    string? Email,
    int Status,
    string StatusName,
    DateTime CreatedAt,
    int? CreatedByUserId,
    DateTime? UpdatedAt,
    int? UpdatedByUserId);

public record UpsertSupplierRequest(
    string Name,
    string Code,
    string? ContactName,
    string? Phone,
    string? Email,
    int Status);
