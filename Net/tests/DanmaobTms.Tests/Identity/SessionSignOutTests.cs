using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class SessionSignOutTests
{
    private const string IpAddress = "203.0.113.7";

    [Fact]
    public async Task Refresh_InactiveUser_ReturnsNullAndRevokesTheFamily()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        await SessionDatabase.DeactivateUserAsync(options, membership.UserId);
        SessionTokens? refreshed = await renewal.RefreshAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        Assert.Null(refreshed);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        int activeTokens = await verify.Set<RefreshToken>().CountAsync(token => token.RevokedAt == null);
        Assert.Equal(0, activeTokens);
    }

    [Fact]
    public async Task Refresh_InactiveAccess_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        await SessionDatabase.DeactivateMembershipAsync(options, membership);
        SessionTokens? refreshed = await renewal.RefreshAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        Assert.Null(refreshed);
    }

    [Fact]
    public async Task SignOut_RevokesTheFamilyAndRecordsLoggedOut()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        await renewal.SignOutAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        SessionTokens? refreshed = await renewal.RefreshAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        Assert.Null(refreshed);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        int loggedOutEvents = await verify.Set<SecurityEvent>().CountAsync(candidate => candidate.EventType == SecurityEventType.LoggedOut);
        Assert.Equal(1, loggedOutEvents);
    }

    [Fact]
    public async Task SignOut_UnknownToken_RevokesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        await renewal.SignOutAsync("0000", IpAddress, CancellationToken.None);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        int activeTokens = await verify.Set<RefreshToken>().CountAsync(token => token.RevokedAt == null);
        Assert.Equal(1, activeTokens);
        int securityEvents = await verify.Set<SecurityEvent>().CountAsync();
        Assert.Equal(1, securityEvents);
    }

    [Fact]
    public async Task RevokeUserSessions_RevokesEveryActiveToken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        PasswordSignInResult signedInAgain = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? second = signedInAgain.Tokens;
        Assert.NotNull(second);
        await renewal.RevokeUserSessionsAsync(membership.UserId, CancellationToken.None);
        SessionTokens? firstRefreshed = await renewal.RefreshAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        Assert.Null(firstRefreshed);
        SessionTokens? secondRefreshed = await renewal.RefreshAsync(second.RefreshToken, IpAddress, CancellationToken.None);
        Assert.Null(secondRefreshed);
    }
}
