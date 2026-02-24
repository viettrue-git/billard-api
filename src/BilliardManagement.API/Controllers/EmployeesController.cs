using BilliardManagement.Application.Common;
using BilliardManagement.Application.DTOs.Employees;
using BilliardManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BilliardManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;
    public EmployeesController(IEmployeeService employeeService) => _employeeService = employeeService;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _employeeService.GetAllAsync();
        return Ok(ApiResponse<List<EmployeeDto>>.Ok(list));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeRequest request)
    {
        try
        {
            var employee = await _employeeService.CreateAsync(request);
            return Ok(ApiResponse<EmployeeDto>.Ok(employee, "Tạo nhân viên thành công"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateEmployeeRequest request)
    {
        try
        {
            var employee = await _employeeService.UpdateAsync(id, request);
            return Ok(ApiResponse<EmployeeDto>.Ok(employee));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _employeeService.DeleteAsync(id);
            return Ok(ApiResponse<string>.Ok("Đã xóa nhân viên"));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<string>.Fail(ex.Message));
        }
    }
}
