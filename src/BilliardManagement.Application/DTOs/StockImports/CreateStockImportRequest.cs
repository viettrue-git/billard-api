namespace BilliardManagement.Application.DTOs.StockImports;

public class CreateStockImportRequest
{
    public DateTime? ImportDate { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string? Note { get; set; }
    public List<CreateStockImportItemRequest> Items { get; set; } = new();
}

public class CreateStockImportItemRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
