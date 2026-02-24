namespace BilliardManagement.Application.DTOs.Employees;
public class CreateEmployeeRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string HireDate { get; set; } = string.Empty;
    public string Role { get; set; } = "Staff";
}
