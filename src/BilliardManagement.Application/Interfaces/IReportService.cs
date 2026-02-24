using BilliardManagement.Application.DTOs.Reports;
namespace BilliardManagement.Application.Interfaces;

public interface IReportService
{
    Task<DailyReportDto> GetDailyReportAsync(DateOnly date);
    Task<List<DailyReportDto>> GetMonthlyReportAsync(int year, int month);
}
