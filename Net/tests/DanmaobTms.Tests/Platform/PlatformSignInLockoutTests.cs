using System;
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

public sealed class PlatformSignInLockoutTests
{
    private const string WrongPassword = "wrong horse battery staple";

    [Fact]
    public async Task SignIn_ThirdWrongPassword_LocksTheAdmin()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        PlatformAdmin stored = await verify.Set<PlatformAdmin>().SingleAsync();
        int lockedOutEvents = await verify.Set<PlatformSecurityEvent>().CountAsync(candidate => candidate.EventType == PlatformSecurityEventType.LockedOut);
        Assert.Equal(PlatformSignInDatabase.Now.AddMinutes(15), stored.LockoutEndsAt);
        Assert.Equal(0, stored.FailedLoginCount);
        Assert.Equal(1, lockedOutEvents);
    }

    [Fact]
    public async Task SignIn_LockedAdminWithRightPassword_ReturnsInvalidCredentials()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        PlatformSignInResult result = await signIn.SignInAsync(PlatformSignInDatabase.Email, PlatformSignInDatabase.Password, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        Assert.Equal(PlatformSignInStatus.InvalidCredentials, result.Status);
        Assert.Null(issuer.LastPlatformAdminId);
    }

    [Fact]
    public async Task SignIn_AfterLockoutEnds_Succeeds()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        clock.Advance(TimeSpan.FromMinutes(15));
        PlatformSignInResult result = await signIn.SignInAsync(PlatformSignInDatabase.Email, PlatformSignInDatabase.Password, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        Assert.Equal(PlatformSignInStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task SignIn_SuccessAfterFailures_ResetsTheFailureCount()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminAsync(options);
        StoppedClock clock = new StoppedClock(PlatformSignInDatabase.Now);
        FakePlatformAccessTokenIssuer issuer = new FakePlatformAccessTokenIssuer();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformSignIn signIn = PlatformSignInDatabase.CreateSignIn(context, issuer, clock);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        await signIn.SignInAsync(PlatformSignInDatabase.Email, WrongPassword, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        PlatformSignInResult result = await signIn.SignInAsync(PlatformSignInDatabase.Email, PlatformSignInDatabase.Password, PlatformSignInDatabase.IpAddress, CancellationToken.None);
        Assert.Equal(PlatformSignInStatus.Succeeded, result.Status);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        PlatformAdmin stored = await verify.Set<PlatformAdmin>().SingleAsync();
        Assert.Equal(0, stored.FailedLoginCount);
    }
}
