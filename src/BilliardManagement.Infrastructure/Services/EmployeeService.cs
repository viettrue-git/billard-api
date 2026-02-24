using BilliardManagement.Application.DTOs.Employees;
using BilliardManagement.Application.Interfaces;
using BilliardManagement.Domain.Entities;
using BilliardManagement.Domain.Enums;
using BilliardManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BilliardManagement.Infrastructure.Services;

public class EmployeeService : IEmployeeService
{
    private readonly AppDbContext _context;
    public EmployeeService(AppDbContext context) => _context = context;

    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        var list = await _context.Employees
            .Include(e => e.User)
            .Where(e => e.IsActive)
            .OrderBy(e => e.FullName)
            .ToListAsync();

        return list.Select(e => new EmployeeDto
        {
            Id = e.Id,
            UserId = e.UserId,
            Username = e.User.Username,
            FullName = e.FullName,
            Phone = e.Phone,
            Address = e.Address,
            HireDate = e.HireDate.ToString("yyyy-MM-dd"),
            IsActive = e.IsActive
        }).ToList();
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request)
    {
        var role = Enum.TryParse<UserRole>(request.Role, out var r) ? r : UserRole.Staff;
        var user = new User
        {
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Email = request.Email,
            Role = role,
            IsActive = true
        };
        _context.Users.Add(user);

        var employee = new Employee
        {
            UserId = user.Id,
            FullName = request.FullName,
            Phone = request.Phone,
            Address = request.Address,
            HireDate = DateOnly.Parse(request.HireDate),
            IsActive = true
        };
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        return new EmployeeDto
        {
            Id = employee.Id,
            UserId = user.Id,
            Username = user.Username,
            FullName = employee.FullName,
            Phone = employee.Phone,
            Address = employee.Address,
            HireDate = employee.HireDate.ToString("yyyy-MM-dd"),
            IsActive = employee.IsActive
        };
    }

    public async Task<EmployeeDto> UpdateAsync(Guid id, CreateEmployeeRequest request)
    {
        var employee = await _context.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id)
            ?? throw new InvalidOperationException("Nhân viên không tồn tại");

        employee.FullName = request.FullName;
        employee.Phone = request.Phone;
        employee.Address = request.Address;
        employee.HireDate = DateOnly.Parse(request.HireDate);
        employee.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new EmployeeDto
        {
            Id = employee.Id,
            UserId = employee.UserId,
            Username = employee.User.Username,
            FullName = employee.FullName,
            Phone = employee.Phone,
            Address = employee.Address,
            HireDate = employee.HireDate.ToString("yyyy-MM-dd"),
            IsActive = employee.IsActive
        };
    }

    public async Task DeleteAsync(Guid id)
    {
        var employee = await _context.Employees.FindAsync(id)
            ?? throw new InvalidOperationException("Nhân viên không tồn tại");
        employee.IsActive = false;
        await _context.SaveChangesAsync();
    }
}
