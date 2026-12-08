using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using DanmaobTms.Tests.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class PlatformSignInRejectionTests
{
    [Fact]
    public async Task SignIn_WrongPassword_CountsTheFailure()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        PlatformAdmin admin = await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        PlatformSignInResult result = await signIn.SignInAsync(PlatformSignInDatabase.Email, "wrong horse battery staple", PlatformSignInDatabase.IpAddress, CancellationToken.None);
        Assert.Equal(PlatformSignInStatus.InvalidCredentials, result.Status);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        PlatformAdmin stored = await verify.Set<PlatformAdmin>().SingleAsync();
        PlatformSecurityEvent securityEvent = await verify.Set<PlatformSecurityEvent>().SingleAsync();
        Assert.Equal(1, stored.FailedLoginCount);
        Assert.Equal(PlatformSecurityEventType.LoginFailed, securityEvent.EventType);
        Assert.Equal(admin.Id, securityEvent.PlatformAdminId);
    }

    [Fact]
    public async Task SignIn_InactiveAdmin_ReturnsInvalidCredentials()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        PlatformAdmin admin = await PlatformSignInDatabase.SeedAdminAsync(options);
        await PlatformSignInDatabase.DeactivateAdminAsync(options, admin.Id);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        PlatformSignInResult result = await signIn.SignInAsync(PlatformSignInDatabase.Email, PlatformSignInDatabase.Password, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        Assert.Equal(PlatformSignInStatus.InvalidCredentials, result.Status);
        Assert.Null(issuer.LastPlatformAdminId);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        PlatformSecurityEvent securityEvent = await verify.Set<PlatformSecurityEvent>().SingleAsync();
        Assert.Equal(admin.Id, securityEvent.PlatformAdminId);
    }

    [Fact]
    public async Task SignIn_AdminWithoutPassword_ReturnsInvalidCredentials()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminWithoutPasswordAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        PlatformSignInResult result = await signIn.SignInAsync(PlatformSignInDatabase.Email, PlatformSignInDatabase.Password, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        Assert.Equal(PlatformSignInStatus.InvalidCredentials, result.Status);
        Assert.Null(issuer.LastPlatformAdminId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SignIn_BlankEmail_ReturnsInvalidCredentials(string email)
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        PlatformSignInResult result = await signIn.SignInAsync(email, PlatformSignInDatabase.Password, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        Assert.Equal(PlatformSignInStatus.InvalidCredentials, result.Status);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        PlatformSecurityEvent securityEvent = await verify.Set<PlatformSecurityEvent>().SingleAsync();
        Assert.Null(securityEvent.PlatformAdminId);
    }

    [Fact]
    public async Task SignIn_EmptyPassword_ReturnsInvalidCredentials()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        PlatformSignInResult result = await signIn.SignInAsync(PlatformSignInDatabase.Email, string.Empty, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        Assert.Equal(PlatformSignInStatus.InvalidCredentials, result.Status);
        Assert.Null(issuer.LastPlatformAdminId);
    }
}
