using BilliardManagement.Application.DTOs.Auth;
namespace BilliardManagement.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
}
