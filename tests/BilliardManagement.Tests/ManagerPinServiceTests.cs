using BilliardManagement.Application.DTOs.Auth;
using BilliardManagement.Infrastructure.Data;
using BilliardManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace BilliardManagement.Tests;

/// <summary>
/// Kiểm tra phần lõi bảo mật của mã PIN quản lý: xác thực, thiết lập lần đầu và khóa chống dò.
/// </summary>
public class ManagerPinServiceTests
{
    private const string ClientKey = "127.0.0.1";

    private static ManagerPinService CreateService(out AppDbContext context)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"pin-tests-{Guid.NewGuid()}")
            .Options;

        context = new AppDbContext(options);
        return new ManagerPinService(context, new MemoryCache(new MemoryCacheOptions()));
    }

    [Fact]
    public async Task IsConfiguredAsync_KhiChuaDatPin_TraVeFalse()
    {
        var service = CreateService(out _);

        Assert.False(await service.IsConfiguredAsync());
    }

    [Fact]
    public async Task VerifyAsync_KhiChuaDatPin_TraVeNotConfigured()
    {
        var service = CreateService(out _);

        var result = await service.VerifyAsync("1234", ClientKey);

        Assert.Equal(ManagerPinResult.NotConfigured, result);
    }

    [Fact]
    public async Task SetPinAsync_LanDau_KhongCanPinHienTai()
    {
        var service = CreateService(out _);

        await service.SetPinAsync(null, "246810");

        Assert.True(await service.IsConfiguredAsync());
        Assert.Equal(ManagerPinResult.Success, await service.VerifyAsync("246810", ClientKey));
    }

    [Theory]
    [InlineData("123")]        // ngắn hơn 4 số
    [InlineData("123456789")]  // dài hơn 8 số
    [InlineData("12a4")]       // có chữ
    [InlineData("")]
    public async Task SetPinAsync_PinSaiDinhDang_NemLoi(string pin)
    {
        var service = CreateService(out _);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SetPinAsync(null, pin));
    }

    [Fact]
    public async Task SetPinAsync_DoiPinVoiPinHienTaiSai_NemLoi()
    {
        var service = CreateService(out _);
        await service.SetPinAsync(null, "246810");

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SetPinAsync("000000", "135790"));

        // PIN cũ vẫn còn hiệu lực
        Assert.Equal(ManagerPinResult.Success, await service.VerifyAsync("246810", ClientKey));
    }

    [Fact]
    public async Task SetPinAsync_DoiPinDung_PinCuHetHieuLuc()
    {
        var service = CreateService(out _);
        await service.SetPinAsync(null, "246810");

        await service.SetPinAsync("246810", "135790");

        Assert.Equal(ManagerPinResult.Success, await service.VerifyAsync("135790", ClientKey));
        Assert.Equal(ManagerPinResult.Invalid, await service.VerifyAsync("246810", ClientKey));
    }

    [Fact]
    public async Task VerifyAsync_KhongGuiPin_TraVeInvalidVaKhongTinhLaLanSai()
    {
        var service = CreateService(out _);
        await service.SetPinAsync(null, "246810");

        // Gọi nhiều hơn ngưỡng khóa nhưng không gửi PIN lên
        for (var i = 0; i < 10; i++)
            Assert.Equal(ManagerPinResult.Invalid, await service.VerifyAsync(null, ClientKey));

        // Không bị khóa, PIN đúng vẫn dùng được
        Assert.Equal(ManagerPinResult.Success, await service.VerifyAsync("246810", ClientKey));
    }

    [Fact]
    public async Task VerifyAsync_SaiPinDuNguong_BiKhoaKeCaKhiSauDoNhapDung()
    {
        var service = CreateService(out _);
        await service.SetPinAsync(null, "246810");

        for (var i = 0; i < 4; i++)
            Assert.Equal(ManagerPinResult.Invalid, await service.VerifyAsync("000000", ClientKey));

        Assert.Equal(ManagerPinResult.LockedOut, await service.VerifyAsync("000000", ClientKey));
        Assert.Equal(ManagerPinResult.LockedOut, await service.VerifyAsync("246810", ClientKey));
    }

    [Fact]
    public async Task VerifyAsync_KhoaTheoTungClient_KhongAnhHuongMayKhac()
    {
        var service = CreateService(out _);
        await service.SetPinAsync(null, "246810");

        for (var i = 0; i < 5; i++)
            await service.VerifyAsync("000000", "10.0.0.1");

        Assert.Equal(ManagerPinResult.LockedOut, await service.VerifyAsync("246810", "10.0.0.1"));
        Assert.Equal(ManagerPinResult.Success, await service.VerifyAsync("246810", "10.0.0.2"));
    }

    [Fact]
    public async Task VerifyAsync_NhapDung_XoaBoDemLanSaiTruocDo()
    {
        var service = CreateService(out _);
        await service.SetPinAsync(null, "246810");

        for (var i = 0; i < 4; i++)
            await service.VerifyAsync("000000", ClientKey);

        Assert.Equal(ManagerPinResult.Success, await service.VerifyAsync("246810", ClientKey));

        // Bộ đếm đã reset nên 4 lần sai tiếp theo vẫn chưa bị khóa
        for (var i = 0; i < 4; i++)
            Assert.Equal(ManagerPinResult.Invalid, await service.VerifyAsync("000000", ClientKey));
    }
}
