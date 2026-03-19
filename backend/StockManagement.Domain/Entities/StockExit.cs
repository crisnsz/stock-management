using StockManagement.Domain.Common;

namespace StockManagement.Domain.Entities;

public class StockExit : AuditableEntity
{
    public int ProductId { get; set; }
    public int InventoryLotId { get; set; }
    public decimal QuantityOut { get; set; }
    public int UnitOfMeasureId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int PaymentTypeId { get; set; }
    public decimal AmountReceived { get; set; }
    public DateTime ExitDate { get; set; }
    public int ProcessedByUserId { get; set; }

    public Product Product { get; set; } = null!;
    public InventoryLot InventoryLot { get; set; } = null!;
    public UnitOfMeasure UnitOfMeasure { get; set; } = null!;
    public PaymentType PaymentType { get; set; } = null!;
    public User ProcessedByUser { get; set; } = null!;
}
