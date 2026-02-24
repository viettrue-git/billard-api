using BilliardManagement.Application.DTOs.Employees;
namespace BilliardManagement.Application.Interfaces;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request);
    Task<EmployeeDto> UpdateAsync(Guid id, CreateEmployeeRequest request);
    Task DeleteAsync(Guid id);
}
