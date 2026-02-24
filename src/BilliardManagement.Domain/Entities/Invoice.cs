using BilliardManagement.Domain.Enums;
namespace BilliardManagement.Domain.Entities;

public class Invoice : BaseEntity
{
    public Guid SessionId { get; set; }
    public decimal SessionAmount { get; set; }
    public decimal FoodAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    public Guid CashierId { get; set; }
    
    public TableSession Session { get; set; } = null!;
    public User Cashier { get; set; } = null!;
}
