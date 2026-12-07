using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class PasswordResetRejectionTests
{
    private const string IpAddress = "203.0.113.7";

    [Fact]
    public async Task Confirm_UsedToken_ReturnsInvalidToken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        string token = await PasswordResetDatabase.SeedTokenAsync(options, membership.UserId, SessionDatabase.Now, SessionDatabase.Now.AddMinutes(30));
        StoppedClock clock = new StoppedClock(SessionDatabase.Now.AddMinutes(5));
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordResetStatus first = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(token, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        PasswordResetStatus second = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(token, "another new password 2026", IpAddress, CancellationToken.None);
        Assert.Equal(PasswordResetStatus.Succeeded, first);
        Assert.Equal(PasswordResetStatus.InvalidToken, second);
    }

    [Fact]
    public async Task Confirm_ExpiredToken_ReturnsInvalidToken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        string token = await PasswordResetDatabase.SeedTokenAsync(options, membership.UserId, SessionDatabase.Now, SessionDatabase.Now.AddMinutes(30));
        StoppedClock clock = new StoppedClock(SessionDatabase.Now.AddMinutes(30));
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordResetStatus status = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(token, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordResetStatus.InvalidToken, status);
    }

    [Theory]
    [InlineData("unknown-token")]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Confirm_UnknownOrBlankToken_ReturnsInvalidToken(string unknownToken)
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        string token = await PasswordResetDatabase.SeedTokenAsync(options, membership.UserId, SessionDatabase.Now, SessionDatabase.Now.AddMinutes(30));
        StoppedClock clock = new StoppedClock(SessionDatabase.Now.AddMinutes(5));
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordResetStatus status = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(unknownToken, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordResetStatus.InvalidToken, status);
    }

    [Fact]
    public async Task Confirm_ShortPassword_ReturnsInvalidPasswordAndKeepsTheToken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        string token = await PasswordResetDatabase.SeedTokenAsync(options, membership.UserId, SessionDatabase.Now, SessionDatabase.Now.AddMinutes(30));
        StoppedClock clock = new StoppedClock(SessionDatabase.Now.AddMinutes(5));
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordResetStatus rejected = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(token, "short pass", IpAddress, CancellationToken.None);
        PasswordResetStatus accepted = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(token, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordResetStatus.InvalidPassword, rejected);
        Assert.Equal(PasswordResetStatus.Succeeded, accepted);
    }

    [Fact]
    public async Task Confirm_InactiveUser_ReturnsInvalidToken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        string token = await PasswordResetDatabase.SeedTokenAsync(options, membership.UserId, SessionDatabase.Now, SessionDatabase.Now.AddMinutes(30));
        await SessionDatabase.DeactivateUserAsync(options, membership.UserId);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now.AddMinutes(5));
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordResetStatus status = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(token, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordResetStatus.InvalidToken, status);
    }
}
