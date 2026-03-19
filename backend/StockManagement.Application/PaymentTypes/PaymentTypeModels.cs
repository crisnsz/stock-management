namespace StockManagement.Application.PaymentTypes;

public record PaymentTypeDto(
    int Id,
    string Name,
    string Code,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record UpsertPaymentTypeRequest(
    string Name,
    string Code,
    string? Description,
    bool IsActive);
