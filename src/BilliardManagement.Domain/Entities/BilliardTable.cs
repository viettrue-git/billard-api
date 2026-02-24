using BilliardManagement.Domain.Enums;
namespace BilliardManagement.Domain.Entities;

public class BilliardTable : BaseEntity
{
    public string TableNumber { get; set; } = string.Empty;
    public TableType TableType { get; set; } = TableType.Standard;
    public decimal HourlyRate { get; set; }
    public TableStatus Status { get; set; } = TableStatus.Available;
    public string? Description { get; set; }
    
    public ICollection<TableSession> Sessions { get; set; } = new List<TableSession>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
