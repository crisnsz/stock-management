using StockManagement.Domain.Common;

namespace StockManagement.Domain.Entities;

public class StockEntry : AuditableEntity
{
    public int ProductId { get; set; }
    public int InventoryLotId { get; set; }
    public decimal QuantityReceived { get; set; }
    public int UnitOfMeasureId { get; set; }
    public int EnteredByUserId { get; set; }
    public int SupplierId { get; set; }
    public string? SupplierContactPerson { get; set; }
    public DateTime EntryDate { get; set; }
    public DateTime ProductionDate { get; set; }
    public DateTime ExpirationDate { get; set; }

    public Product Product { get; set; } = null!;
    public InventoryLot InventoryLot { get; set; } = null!;
    public UnitOfMeasure UnitOfMeasure { get; set; } = null!;
    public User EnteredByUser { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
}
