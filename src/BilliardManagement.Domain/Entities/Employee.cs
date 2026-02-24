namespace BilliardManagement.Domain.Entities;

public class Employee : BaseEntity
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public DateOnly HireDate { get; set; }
    public bool IsActive { get; set; } = true;
    
    public User User { get; set; } = null!;
    public ICollection<WorkSchedule> WorkSchedules { get; set; } = new List<WorkSchedule>();
}
