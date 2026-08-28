namespace BilliardManagement.Domain.Entities;

public class StockImportItem : BaseEntity
{
    public Guid StockImportId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineAmount { get; set; }

    public StockImport StockImport { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
