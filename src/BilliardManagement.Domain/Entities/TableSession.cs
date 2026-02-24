using BilliardManagement.Domain.Enums;
namespace BilliardManagement.Domain.Entities;

public class TableSession : BaseEntity
{
    public Guid TableId { get; set; }
    public Guid OpenedBy { get; set; }
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
    public int? TotalMinutes { get; set; }
    public decimal? TableAmount { get; set; }
    public decimal? FoodAmount { get; set; }
    public decimal? TotalAmount { get; set; }
    public SessionStatus Status { get; set; } = SessionStatus.Active;
    public string? Notes { get; set; }
    
    public BilliardTable Table { get; set; } = null!;
    public User OpenedByUser { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public Invoice? Invoice { get; set; }
}
