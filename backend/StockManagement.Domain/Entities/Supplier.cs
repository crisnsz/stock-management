using StockManagement.Domain.Common;
using StockManagement.Domain.Enums;

namespace StockManagement.Domain.Entities;

public class Supplier : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public SupplierStatus Status { get; set; } = SupplierStatus.Active;

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<InventoryLot> InventoryLots { get; set; } = new List<InventoryLot>();
}
