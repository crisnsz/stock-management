namespace StockManagement.Application.UnitsOfMeasure;

public record UnitOfMeasureDto(
    int Id,
    string Name,
    string Code,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record UpsertUnitOfMeasureRequest(
    string Name,
    string Code,
    string? Description,
    bool IsActive);
