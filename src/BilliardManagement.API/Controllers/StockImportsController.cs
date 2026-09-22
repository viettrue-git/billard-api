using System.Security.Claims;
using BilliardManagement.API.Filters;
using BilliardManagement.Application.Common;
using BilliardManagement.Application.DTOs.StockImports;
using BilliardManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BilliardManagement.API.Controllers;

[ApiController]
[Route("api/stock-imports")]
[Authorize(Roles = "Admin")]
[RequireManagerPin]
public class StockImportsController : ControllerBase
{
    private readonly IStockImportService _service;
    public StockImportsController(IStockImportService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _service.GetAllAsync();
        return Ok(ApiResponse<List<StockImportDto>>.Ok(list));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStockImportRequest request)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var result = await _service.CreateAsync(request, userId);
            return Ok(ApiResponse<StockImportDto>.Ok(result, "Nhập hàng thành công"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateStockImportRequest request)
    {
        try
        {
            var result = await _service.UpdateAsync(id, request);
            return Ok(ApiResponse<StockImportDto>.Ok(result, "Cập nhật phiếu nhập thành công"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPost("{id}/void")]
    public async Task<IActionResult> Void(Guid id)
    {
        try
        {
            await _service.VoidAsync(id);
            return Ok(ApiResponse<string>.Ok("Đã hủy phiếu nhập"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }
}
