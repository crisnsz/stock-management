using StockManagement.Domain.Common;
using StockManagement.Domain.Enums;

namespace StockManagement.Domain.Entities;

public class Product : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public int UnitOfMeasureId { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Active;

    public Supplier Supplier { get; set; } = null!;
    public UnitOfMeasure UnitOfMeasure { get; set; } = null!;
    public ICollection<InventoryLot> InventoryLots { get; set; } = new List<InventoryLot>();
}
