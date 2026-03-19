namespace StockManagement.Application.Dashboard;

public record DashboardMovementDto(
    int Id,
    string ProductCode,
    string ProductName,
    string LotNumber,
    decimal Quantity,
    DateTime Date,
    string PerformedBy,
    string ContextName);

public record DashboardSummaryDto(
    int TotalProducts,
    int TotalSuppliers,
    int TotalLots,
    decimal TotalAvailableStock,
    int ActiveProducts,
    int DisabledProducts,
    int DiscontinuedProducts,
    IReadOnlyCollection<DashboardMovementDto> LatestEntries,
    IReadOnlyCollection<DashboardMovementDto> LatestExits);
