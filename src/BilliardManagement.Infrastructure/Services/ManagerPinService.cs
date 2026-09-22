using System.Text.RegularExpressions;
using BilliardManagement.Application.DTOs.Auth;
using BilliardManagement.Application.Interfaces;
using BilliardManagement.Domain.Entities;
using BilliardManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace BilliardManagement.Infrastructure.Services;

public class ManagerPinService : IManagerPinService
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan FailWindow = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(5);
    private static readonly Regex PinFormat = new(@"^\d{4,8}$", RegexOptions.Compiled);

    private readonly AppDbContext _context;
    private readonly IMemoryCache _cache;

    public ManagerPinService(AppDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<bool> IsConfiguredAsync()
    {
        var hash = await GetPinHashAsync();
        return !string.IsNullOrEmpty(hash);
    }

    public async Task<ManagerPinResult> VerifyAsync(string? pin, string clientKey)
    {
        if (_cache.TryGetValue(LockKey(clientKey), out _))
            return ManagerPinResult.LockedOut;

        var hash = await GetPinHashAsync();
        if (string.IsNullOrEmpty(hash))
            return ManagerPinResult.NotConfigured;

        // Không tính là lần nhập sai khi client hoàn toàn không gửi PIN lên,
        // tránh việc một lỗi phía UI làm khóa nhầm người dùng hợp lệ.
        if (string.IsNullOrWhiteSpace(pin))
            return ManagerPinResult.Invalid;

        if (BCrypt.Net.BCrypt.Verify(pin, hash))
        {
            _cache.Remove(FailKey(clientKey));
            return ManagerPinResult.Success;
        }

        return RegisterFailure(clientKey);
    }

    public async Task SetPinAsync(string? currentPin, string newPin)
    {
        if (!PinFormat.IsMatch(newPin ?? string.Empty))
            throw new InvalidOperationException("Mã PIN phải gồm 4 đến 8 chữ số");

        var setting = await _context.AppSettings
            .FirstOrDefaultAsync(s => s.Key == AppSetting.ManagerPinHashKey);

        var isConfigured = setting != null && !string.IsNullOrEmpty(setting.Value);
        if (isConfigured && !BCrypt.Net.BCrypt.Verify(currentPin ?? string.Empty, setting!.Value))
            throw new InvalidOperationException("Mã PIN hiện tại không đúng");

        var newHash = BCrypt.Net.BCrypt.HashPassword(newPin);
        if (setting == null)
        {
            _context.AppSettings.Add(new AppSetting
            {
                Key = AppSetting.ManagerPinHashKey,
                Value = newHash
            });
        }
        else
        {
            setting.Value = newHash;
            setting.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    private async Task<string?> GetPinHashAsync()
    {
        return await _context.AppSettings
            .Where(s => s.Key == AppSetting.ManagerPinHashKey)
            .Select(s => s.Value)
            .FirstOrDefaultAsync();
    }

    private ManagerPinResult RegisterFailure(string clientKey)
    {
        var attempts = _cache.TryGetValue<int>(FailKey(clientKey), out var current) ? current + 1 : 1;

        if (attempts >= MaxFailedAttempts)
        {
            _cache.Set(LockKey(clientKey), true, LockDuration);
            _cache.Remove(FailKey(clientKey));
            return ManagerPinResult.LockedOut;
        }

        _cache.Set(FailKey(clientKey), attempts, FailWindow);
        return ManagerPinResult.Invalid;
    }

    private static string FailKey(string clientKey) => $"manager-pin:fail:{clientKey}";
    private static string LockKey(string clientKey) => $"manager-pin:lock:{clientKey}";
}
