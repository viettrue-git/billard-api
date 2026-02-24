using BilliardManagement.Application.DTOs.Products;
namespace BilliardManagement.Application.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync(Guid? categoryId = null);
    Task<ProductDto> CreateAsync(CreateProductRequest request);
    Task<ProductDto> UpdateAsync(Guid id, CreateProductRequest request);
    Task DeleteAsync(Guid id);
}
