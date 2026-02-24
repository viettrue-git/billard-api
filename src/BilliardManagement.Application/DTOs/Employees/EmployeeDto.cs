namespace BilliardManagement.Application.DTOs.Employees;
public class EmployeeDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string HireDate { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
