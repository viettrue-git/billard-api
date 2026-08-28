namespace BilliardManagement.Application.DTOs.StockImports;

public class StockImportDto
{
    public Guid Id { get; set; }
    public DateTime ImportDate { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? Note { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public bool IsVoided { get; set; }
    public List<StockImportItemDto> Items { get; set; } = new();
}

public class StockImportItemDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineAmount { get; set; }
}
