using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using DanmaobTms.Tests.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class PlatformSignInTests
{
    [Fact]
    public async Task SignIn_RightPassword_ReturnsTheAccessToken()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        PlatformAdmin admin = await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        PlatformSignInResult result = await signIn.SignInAsync(PlatformSignInDatabase.Email, PlatformSignInDatabase.Password, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        IssuedAccessToken? accessToken = result.AccessToken;
        Assert.Equal(PlatformSignInStatus.Succeeded, result.Status);
        Assert.NotNull(accessToken);
        Assert.Equal(FakePlatformAccessTokenIssuer.Token, accessToken.Token);
        Assert.Equal(admin.Id, issuer.LastPlatformAdminId);
    }

    [Fact]
    public async Task SignIn_RightPassword_RecordsLoginSucceeded()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        PlatformAdmin admin = await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, PlatformSignInDatabase.Password, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        PlatformSecurityEvent securityEvent = await verify.Set<PlatformSecurityEvent>().SingleAsync();
        Assert.Equal(PlatformSecurityEventType.LoginSucceeded, securityEvent.EventType);
        Assert.Equal(admin.Id, securityEvent.PlatformAdminId);
        Assert.Equal(PlatformSignInDatabase.IpAddress, securityEvent.IpAddress);
        Assert.Equal(PlatformSignInDatabase.Now, securityEvent.OccurredAt);
    }

    [Fact]
    public async Task SignIn_EmailWithSpacesAndCapitals_Succeeds()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        PlatformSignInResult result = await signIn.SignInAsync("  ROOT@Example.com ", PlatformSignInDatabase.Password, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        Assert.Equal(PlatformSignInStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task SignIn_UnknownEmail_RecordsLoginFailedWithoutAdmin()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        PlatformSignInResult result = await signIn.SignInAsync("nobody@example.com", PlatformSignInDatabase.Password, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        Assert.Equal(PlatformSignInStatus.InvalidCredentials, result.Status);
        Assert.Null(result.AccessToken);
        Assert.Null(issuer.LastPlatformAdminId);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        PlatformSecurityEvent securityEvent = await verify.Set<PlatformSecurityEvent>().SingleAsync();
        Assert.Equal(PlatformSecurityEventType.LoginFailed, securityEvent.EventType);
        Assert.Null(securityEvent.PlatformAdminId);
    }
}
