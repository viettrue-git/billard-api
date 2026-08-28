using BilliardManagement.Application.DTOs.StockImports;
using BilliardManagement.Application.Interfaces;
using BilliardManagement.Domain.Entities;
using BilliardManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BilliardManagement.Infrastructure.Services;

public class StockImportService : IStockImportService
{
    private readonly AppDbContext _context;
    public StockImportService(AppDbContext context) => _context = context;

    public async Task<List<StockImportDto>> GetAllAsync()
    {
        var stockImports = await _context.StockImports
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Include(s => s.CreatedByUser)
            .OrderByDescending(s => s.ImportDate)
            .ToListAsync();

        return stockImports.Select(MapToDto).ToList();
    }

    public async Task<StockImportDto> CreateAsync(CreateStockImportRequest request, Guid createdBy)
    {
        var stockImport = new StockImport
        {
            ImportDate = request.ImportDate ?? DateTime.UtcNow,
            SupplierName = request.SupplierName,
            Note = request.Note,
            CreatedBy = createdBy
        };

        stockImport.TotalAmount = await BuildItemsAsync(stockImport, request.Items);
        stockImport.CreatedByUser = await _context.Users.FindAsync(createdBy)
            ?? throw new InvalidOperationException("Người dùng không tồn tại");

        _context.StockImports.Add(stockImport);
        await _context.SaveChangesAsync();

        return MapToDto(stockImport);
    }

    public async Task<StockImportDto> UpdateAsync(Guid id, CreateStockImportRequest request)
    {
        var stockImport = await _context.StockImports
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Include(s => s.CreatedByUser)
            .FirstOrDefaultAsync(s => s.Id == id)
            ?? throw new InvalidOperationException("Phiếu nhập không tồn tại");

        if (stockImport.IsVoided)
            throw new InvalidOperationException("Không thể sửa phiếu nhập đã bị hủy");

        foreach (var item in stockImport.Items)
        {
            item.Product.Stock -= item.Quantity;
        }
        _context.StockImportItems.RemoveRange(stockImport.Items);
        stockImport.Items.Clear();

        stockImport.SupplierName = request.SupplierName;
        stockImport.ImportDate = request.ImportDate ?? stockImport.ImportDate;
        stockImport.Note = request.Note;
        stockImport.TotalAmount = await BuildItemsAsync(stockImport, request.Items);

        await _context.SaveChangesAsync();

        return MapToDto(stockImport);
    }

    private async Task<decimal> BuildItemsAsync(StockImport stockImport, List<CreateStockImportItemRequest> itemRequests)
    {
        if (itemRequests.Count == 0)
            throw new InvalidOperationException("Phiếu nhập phải có ít nhất một sản phẩm");

        decimal totalAmount = 0;
        foreach (var itemRequest in itemRequests)
        {
            if (itemRequest.Quantity <= 0)
                throw new InvalidOperationException("Số lượng phải lớn hơn 0");
            if (itemRequest.UnitPrice < 0)
                throw new InvalidOperationException("Đơn giá không được nhỏ hơn 0");

            var product = await _context.Products.FindAsync(itemRequest.ProductId)
                ?? throw new InvalidOperationException("Sản phẩm không tồn tại");

            var lineAmount = itemRequest.Quantity * itemRequest.UnitPrice;
            totalAmount += lineAmount;

            var item = new StockImportItem
            {
                ProductId = itemRequest.ProductId,
                Quantity = itemRequest.Quantity,
                UnitPrice = itemRequest.UnitPrice,
                LineAmount = lineAmount,
                Product = product
            };
            // Explicitly Add to the DbSet (not just the nav collection): StockImport may already be
            // tracked (Update path), and EF Core won't infer Added state via fixup alone for an entity
            // whose key is already client-set (Guid.NewGuid() in BaseEntity), causing it to be treated
            // as Modified and collide with the just-deleted row's Id.
            _context.StockImportItems.Add(item);
            stockImport.Items.Add(item);

            product.Stock += itemRequest.Quantity;
        }
        return totalAmount;
    }

    public async Task VoidAsync(Guid id)
    {
        var stockImport = await _context.StockImports
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(s => s.Id == id)
            ?? throw new InvalidOperationException("Phiếu nhập không tồn tại");

        if (stockImport.IsVoided)
            throw new InvalidOperationException("Phiếu nhập đã bị hủy");

        foreach (var item in stockImport.Items)
        {
            item.Product.Stock -= item.Quantity;
        }

        stockImport.IsVoided = true;
        stockImport.VoidedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    private static StockImportDto MapToDto(StockImport s) => new()
    {
        Id = s.Id,
        ImportDate = s.ImportDate,
        SupplierName = s.SupplierName,
        TotalAmount = s.TotalAmount,
        Note = s.Note,
        CreatedByName = s.CreatedByUser?.Username ?? string.Empty,
        IsVoided = s.IsVoided,
        Items = s.Items.Select(i => new StockImportItemDto
        {
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? string.Empty,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            LineAmount = i.LineAmount
        }).ToList()
    };
}
