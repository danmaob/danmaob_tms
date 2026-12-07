using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class PasswordResetConfirmTests
{
    private const string IpAddress = "203.0.113.7";

    [Fact]
    public async Task Confirm_ValidToken_ChangesThePassword()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        string token = await PasswordResetDatabase.SeedTokenAsync(options, membership.UserId, SessionDatabase.Now, SessionDatabase.Now.AddMinutes(30));
        StoppedClock clock = new StoppedClock(SessionDatabase.Now.AddMinutes(5));
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordResetStatus status = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(token, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        PasswordSignInResult withNew = await SessionDatabase.CreateSignIn(verify, clock).SignInAsync(SessionDatabase.Email, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        PasswordSignInResult withOld = await SessionDatabase.CreateSignIn(verify, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordResetStatus.Succeeded, status);
        Assert.Equal(PasswordSignInStatus.Succeeded, withNew.Status);
        Assert.Equal(PasswordSignInStatus.InvalidCredentials, withOld.Status);
    }

    [Fact]
    public async Task Confirm_ValidToken_UsesTheTokenAndRecordsTheEvent()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        string token = await PasswordResetDatabase.SeedTokenAsync(options, membership.UserId, SessionDatabase.Now, SessionDatabase.Now.AddMinutes(30));
        StoppedClock clock = new StoppedClock(SessionDatabase.Now.AddMinutes(5));
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordResetStatus status = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(token, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        PasswordResetToken stored = await verify.Set<PasswordResetToken>().SingleAsync();
        SecurityEvent reset = await verify.Set<SecurityEvent>().SingleAsync(candidate => candidate.EventType == SecurityEventType.PasswordReset);
        Assert.Equal(PasswordResetStatus.Succeeded, status);
        Assert.Equal(SessionDatabase.Now.AddMinutes(5), stored.UsedAt);
        Assert.Equal(membership.UserId, reset.UserId);
        Assert.Equal(IpAddress, reset.IpAddress);
        Assert.Empty(sender.Messages);
    }

    [Fact]
    public async Task Confirm_ValidToken_RevokesEverySession()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        string token = await PasswordResetDatabase.SeedTokenAsync(options, membership.UserId, SessionDatabase.Now, SessionDatabase.Now.AddMinutes(30));
        StoppedClock clock = new StoppedClock(SessionDatabase.Now.AddMinutes(5));
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        PasswordResetStatus status = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(token, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        SessionTokens? refreshed = await SessionDatabase.CreateRenewal(context, clock).RefreshAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordResetStatus.Succeeded, status);
        Assert.Null(refreshed);
    }

    [Fact]
    public async Task Confirm_LockedUser_UnlocksTheAccount()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        string token = await PasswordResetDatabase.SeedTokenAsync(options, membership.UserId, SessionDatabase.Now, SessionDatabase.Now.AddMinutes(30));
        StoppedClock clock = new StoppedClock(SessionDatabase.Now.AddMinutes(5));
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, "wrong password 0001", IpAddress, CancellationToken.None);
        await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, "wrong password 0001", IpAddress, CancellationToken.None);
        await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, "wrong password 0001", IpAddress, CancellationToken.None);
        PasswordResetStatus status = await PasswordResetDatabase.CreateReset(context, clock, sender).ConfirmAsync(token, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        PasswordSignInResult withNew = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, PasswordResetDatabase.NewPassword, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordResetStatus.Succeeded, status);
        Assert.Equal(PasswordSignInStatus.Succeeded, withNew.Status);
    }
}
