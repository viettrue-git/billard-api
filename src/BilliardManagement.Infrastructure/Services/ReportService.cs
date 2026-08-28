using BilliardManagement.Application.DTOs.Reports;
using BilliardManagement.Application.Interfaces;
using BilliardManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BilliardManagement.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;
    public ReportService(AppDbContext context) => _context = context;

    public async Task<DailyReportDto> GetDailyReportAsync(DateOnly date)
    {
        var start = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = date.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        var invoices = await _context.Invoices
            .Where(i => i.PaidAt >= start && i.PaidAt <= end)
            .ToListAsync();

        var purchaseAmount = await _context.StockImports
            .Where(s => !s.IsVoided && s.ImportDate >= start && s.ImportDate <= end)
            .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

        return new DailyReportDto
        {
            Date = date.ToString("yyyy-MM-dd"),
            TotalRevenue = invoices.Sum(i => i.FinalAmount),
            TableRevenue = invoices.Sum(i => i.SessionAmount),
            FoodRevenue = invoices.Sum(i => i.FoodAmount),
            TotalSessions = invoices.Count,
            TotalOrders = await _context.OrderItems
                .Where(o => o.CreatedAt >= start && o.CreatedAt <= end)
                .CountAsync(),
            PurchaseAmount = purchaseAmount
        };
    }

    public async Task<List<DailyReportDto>> GetMonthlyReportAsync(int year, int month)
    {
        var daysInMonth = DateTime.DaysInMonth(year, month);
        var result = new List<DailyReportDto>();
        for (int day = 1; day <= daysInMonth; day++)
        {
            var date = new DateOnly(year, month, day);
            result.Add(await GetDailyReportAsync(date));
        }
        return result;
    }
}
