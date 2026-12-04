using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class PasswordSignInLockoutTests
{
    private const string IpAddress = "203.0.113.7";
    private const string WrongPassword = "wrong horse battery staple";

    [Fact]
    public async Task SignIn_ThirdWrongPassword_LocksTheAccount()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        User user = await verify.Set<User>().SingleAsync();
        Assert.Equal(SessionDatabase.Now.AddMinutes(15), user.LockoutEndsAt);
        Assert.Equal(0, user.FailedLoginCount);
        int lockedOutEvents = await verify.Set<SecurityEvent>().CountAsync(candidate => candidate.EventType == SecurityEventType.LockedOut);
        Assert.Equal(1, lockedOutEvents);
    }

    [Fact]
    public async Task SignIn_LockedAccountWithRightPassword_ReturnsInvalidCredentials()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.InvalidCredentials, result.Status);
    }

    [Fact]
    public async Task SignIn_AfterLockoutEnds_Succeeds()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        clock.Advance(TimeSpan.FromMinutes(15));
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task SignIn_SuccessAfterFailures_ResetsTheFailureCount()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.Succeeded, result.Status);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        User user = await verify.Set<User>().SingleAsync();
        Assert.Equal(0, user.FailedLoginCount);
    }

    [Fact]
    public async Task SignIn_InactiveUser_ReturnsInvalidCredentials()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        await SessionDatabase.DeactivateUserAsync(options, membership.UserId);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.InvalidCredentials, result.Status);
    }

    [Fact]
    public async Task SignIn_InactiveCompany_ReturnsInvalidCredentials()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        await SessionDatabase.DeactivateTenantAsync(options, membership.TenantId);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.InvalidCredentials, result.Status);
    }

    [Fact]
    public async Task SignIn_InactiveAccount_ReturnsInvalidCredentials()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        await SessionDatabase.DeactivateAccountAsync(options, membership.CustomerAccountId);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.InvalidCredentials, result.Status);
    }

    [Fact]
    public async Task SignIn_TwoActiveCompanies_ReturnsCompanySelectionRequired()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        await SessionDatabase.AddSecondCompanyAsync(options, membership);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.CompanySelectionRequired, result.Status);
        Assert.Null(result.Tokens);
    }
}
