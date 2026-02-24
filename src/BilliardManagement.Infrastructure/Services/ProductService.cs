using BilliardManagement.Application.DTOs.Products;
using BilliardManagement.Application.Interfaces;
using BilliardManagement.Domain.Entities;
using BilliardManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BilliardManagement.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;
    public ProductService(AppDbContext context) => _context = context;

    public async Task<List<ProductDto>> GetAllAsync(Guid? categoryId = null)
    {
        var query = _context.Products.Include(p => p.Category).Where(p => p.IsActive);
        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);

        var list = await query.OrderBy(p => p.Name).ToListAsync();
        return list.Select(p => new ProductDto
        {
            Id = p.Id,
            CategoryId = p.CategoryId,
            CategoryName = p.Category.Name,
            Name = p.Name,
            Price = p.Price,
            Unit = p.Unit,
            Stock = p.Stock,
            ImageUrl = p.ImageUrl,
            IsActive = p.IsActive
        }).ToList();
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        var product = new Product
        {
            CategoryId = request.CategoryId,
            Name = request.Name,
            Price = request.Price,
            Unit = request.Unit,
            Stock = request.Stock,
            ImageUrl = request.ImageUrl,
            IsActive = true
        };
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        await _context.Entry(product).Reference(p => p.Category).LoadAsync();
        return new ProductDto
        {
            Id = product.Id,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.Name,
            Name = product.Name,
            Price = product.Price,
            Unit = product.Unit,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            IsActive = product.IsActive
        };
    }

    public async Task<ProductDto> UpdateAsync(Guid id, CreateProductRequest request)
    {
        var product = await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new InvalidOperationException("Sản phẩm không tồn tại");

        product.CategoryId = request.CategoryId;
        product.Name = request.Name;
        product.Price = request.Price;
        product.Unit = request.Unit;
        product.Stock = request.Stock;
        product.ImageUrl = request.ImageUrl;
        product.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new ProductDto
        {
            Id = product.Id,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.Name,
            Name = product.Name,
            Price = product.Price,
            Unit = product.Unit,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            IsActive = product.IsActive
        };
    }

    public async Task DeleteAsync(Guid id)
    {
        var product = await _context.Products.FindAsync(id)
            ?? throw new InvalidOperationException("Sản phẩm không tồn tại");
        product.IsActive = false;
        await _context.SaveChangesAsync();
    }
}
