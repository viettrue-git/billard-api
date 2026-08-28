namespace BilliardManagement.Application.DTOs.Reports;
public class DailyReportDto
{
    public string Date { get; set; } = string.Empty;
    public decimal TotalRevenue { get; set; }
    public decimal TableRevenue { get; set; }
    public decimal FoodRevenue { get; set; }
    public int TotalSessions { get; set; }
    public int TotalOrders { get; set; }
    public decimal PurchaseAmount { get; set; }
}
