using StockManagement.Domain.Common;

namespace StockManagement.Domain.Entities;

public class InventoryLot : AuditableEntity
{
    public string LotNumber { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int SupplierId { get; set; }
    public decimal QuantityAvailable { get; set; }
    public DateTime ProductionDate { get; set; }
    public DateTime ExpirationDate { get; set; }

    public Product Product { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
    public ICollection<StockEntry> StockEntries { get; set; } = new List<StockEntry>();
    public ICollection<StockExit> StockExits { get; set; } = new List<StockExit>();
}
