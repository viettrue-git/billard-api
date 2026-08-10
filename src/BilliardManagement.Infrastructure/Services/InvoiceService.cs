using BilliardManagement.Application.DTOs.Invoices;
using BilliardManagement.Application.DTOs.Sessions;
using BilliardManagement.Application.Interfaces;
using BilliardManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BilliardManagement.Infrastructure.Services;

public class InvoiceService : IInvoiceService
{
    private readonly AppDbContext _context;

    public InvoiceService(AppDbContext context) => _context = context;

    public async Task<List<InvoiceDto>> GetAllAsync()
    {
        var invoices = await _context.Invoices
            .Include(i => i.Session).ThenInclude(s => s.Table)
            .Include(i => i.Session).ThenInclude(s => s.OrderItems).ThenInclude(o => o.Product)
            .Include(i => i.Cashier).ThenInclude(c => c.Employee)
            .OrderByDescending(i => i.PaidAt)
            .ToListAsync();

        return invoices.Select(MapToInvoiceDto).ToList();
    }

    private static InvoiceDto MapToInvoiceDto(Domain.Entities.Invoice i) => new()
    {
        Id = i.Id,
        SessionId = i.SessionId,
        TableNumber = i.Session.Table?.TableNumber ?? string.Empty,
        SessionAmount = i.SessionAmount,
        FoodAmount = i.FoodAmount,
        DiscountAmount = i.DiscountAmount,
        FinalAmount = i.FinalAmount,
        TotalMinutes = i.Session.TotalMinutes,
        PaymentMethod = i.PaymentMethod.ToString(),
        PaidAt = i.PaidAt,
        CashierName = i.Cashier.Employee?.FullName ?? i.Cashier.Username,
        OrderItems = i.Session.OrderItems.Select(o => new OrderItemDto
        {
            Id = o.Id,
            ProductId = o.ProductId,
            ProductName = o.Product?.Name ?? string.Empty,
            Quantity = o.Quantity,
            UnitPrice = o.UnitPrice,
            Note = o.Note
        }).ToList()
    };
}
