using BilliardManagement.Application.DTOs.StockImports;

namespace BilliardManagement.Application.Interfaces;

public interface IStockImportService
{
    Task<List<StockImportDto>> GetAllAsync();
    Task<StockImportDto> CreateAsync(CreateStockImportRequest request, Guid createdBy);
    Task<StockImportDto> UpdateAsync(Guid id, CreateStockImportRequest request);
    Task VoidAsync(Guid id);
}
