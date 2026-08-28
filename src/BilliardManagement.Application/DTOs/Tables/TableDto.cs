namespace BilliardManagement.Application.DTOs.Tables;
public class TableDto
{
    public Guid Id { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public string TableType { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ActiveSessionDto? CurrentSession { get; set; }
}

public class ActiveSessionDto
{
    public Guid SessionId { get; set; }
    public DateTime OpenedAt { get; set; }
    public string OpenedByName { get; set; } = string.Empty;
    public decimal CurrentAmount { get; set; }
    public decimal FoodAmount { get; set; }
}
