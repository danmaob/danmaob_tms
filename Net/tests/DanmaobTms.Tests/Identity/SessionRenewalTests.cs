using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class SessionRenewalTests
{
    private const string IpAddress = "203.0.113.7";

    [Fact]
    public async Task Refresh_ActiveToken_ReturnsNewTokens()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        clock.Advance(TimeSpan.FromHours(1));
        SessionTokens? second = await renewal.RefreshAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        Assert.NotNull(second);
        Assert.NotEqual(first.RefreshToken, second.RefreshToken);
        Assert.Equal(SessionDatabase.Now.AddHours(1).AddMinutes(15), second.AccessTokenExpiresAt);
        Assert.Equal(first.RefreshTokenExpiresAt, second.RefreshTokenExpiresAt);
    }

    [Fact]
    public async Task Refresh_ActiveToken_ReplacesTheUsedTokenInTheSameFamily()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        SessionTokens? second = await renewal.RefreshAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        Assert.NotNull(second);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        List<RefreshToken> storedTokens = await verify.Set<RefreshToken>().ToListAsync();
        Assert.Equal(2, storedTokens.Count);
        RefreshToken used = storedTokens.Single(token => token.ReplacedByTokenId is not null);
        RefreshToken replacement = storedTokens.Single(token => token.ReplacedByTokenId is null);
        Assert.Equal(replacement.Id, used.ReplacedByTokenId);
        Assert.Equal(used.FamilyId, replacement.FamilyId);
        Assert.NotNull(used.RevokedAt);
        Assert.Null(replacement.RevokedAt);
    }

    [Fact]
    public async Task Refresh_ReusedToken_RevokesTheWholeFamily()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        SessionTokens? second = await renewal.RefreshAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        Assert.NotNull(second);
        SessionTokens? reused = await renewal.RefreshAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        Assert.Null(reused);
        SessionTokens? afterReuse = await renewal.RefreshAsync(second.RefreshToken, IpAddress, CancellationToken.None);
        Assert.Null(afterReuse);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        int activeTokens = await verify.Set<RefreshToken>().CountAsync(token => token.RevokedAt == null);
        Assert.Equal(0, activeTokens);
        int reusedEvents = await verify.Set<SecurityEvent>().CountAsync(candidate => candidate.EventType == SecurityEventType.RefreshTokenReused);
        Assert.Equal(1, reusedEvents);
    }

    [Fact]
    public async Task Refresh_UnknownToken_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        SessionTokens? refreshed = await renewal.RefreshAsync("0000", IpAddress, CancellationToken.None);
        Assert.Null(refreshed);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Refresh_BlankToken_ReturnsNull(string refreshToken)
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        SessionTokens? refreshed = await renewal.RefreshAsync(refreshToken, IpAddress, CancellationToken.None);
        Assert.Null(refreshed);
    }

    [Fact]
    public async Task Refresh_ExpiredToken_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignInResult signedIn = await SessionDatabase.CreateSignIn(context, clock).SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? first = signedIn.Tokens;
        Assert.NotNull(first);
        SessionRenewal renewal = SessionDatabase.CreateRenewal(context, clock);
        clock.Advance(TimeSpan.FromDays(7));
        SessionTokens? refreshed = await renewal.RefreshAsync(first.RefreshToken, IpAddress, CancellationToken.None);
        Assert.Null(refreshed);
    }
}
