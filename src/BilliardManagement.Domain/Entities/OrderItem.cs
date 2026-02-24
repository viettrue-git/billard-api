namespace BilliardManagement.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid SessionId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Note { get; set; }
    
    public TableSession Session { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
