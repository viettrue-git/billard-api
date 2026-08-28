namespace BilliardManagement.Domain.Entities;

public class StockImport : BaseEntity
{
    public DateTime ImportDate { get; set; } = DateTime.UtcNow;
    public string SupplierName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? Note { get; set; }
    public Guid CreatedBy { get; set; }
    public bool IsVoided { get; set; } = false;
    public DateTime? VoidedAt { get; set; }

    public User CreatedByUser { get; set; } = null!;
    public ICollection<StockImportItem> Items { get; set; } = new List<StockImportItem>();
}
