using BilliardManagement.Application.DTOs.Invoices;

namespace BilliardManagement.Application.Interfaces;

public interface IInvoiceService
{
    Task<List<InvoiceDto>> GetAllAsync();
}
