using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class PasswordSignInTests
{
    private const string IpAddress = "203.0.113.7";
    private const string WrongPassword = "wrong horse battery staple";

    [Fact]
    public async Task SignIn_ValidCredentials_ReturnsTokensForTheOnlyCompany()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.Succeeded, result.Status);
        SessionTokens? tokens = result.Tokens;
        Assert.NotNull(tokens);
        JsonWebToken accessToken = new JsonWebToken(tokens.AccessToken);
        Assert.Equal(membership.UserId.ToString(), accessToken.GetClaim("sub").Value);
        Assert.Equal(membership.TenantId.ToString(), accessToken.GetClaim("tenant_id").Value);
        Assert.Equal(SessionDatabase.Now.AddMinutes(15), tokens.AccessTokenExpiresAt);
        Assert.Equal(SessionDatabase.Now.AddDays(7), tokens.RefreshTokenExpiresAt);
    }

    [Fact]
    public async Task SignIn_ValidCredentials_StoresOnlyTheHashOfTheRefreshToken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        SessionTokens? tokens = result.Tokens;
        Assert.NotNull(tokens);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        RefreshToken stored = await verify.Set<RefreshToken>().SingleAsync();
        Assert.Equal(new RandomRefreshTokenSecrets().ComputeHash(tokens.RefreshToken), stored.TokenHash);
        Assert.Equal(membership.UserId, stored.UserId);
        Assert.Equal(membership.TenantId, stored.TenantId);
        Assert.Equal(SessionClientType.Web, stored.ClientType);
    }

    [Fact]
    public async Task SignIn_ValidCredentials_RecordsLoginSucceeded()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        SecurityEvent securityEvent = await verify.Set<SecurityEvent>().SingleAsync();
        Assert.Equal(SecurityEventType.LoginSucceeded, securityEvent.EventType);
        Assert.Equal(membership.UserId, securityEvent.UserId);
        Assert.Equal(membership.TenantId, securityEvent.TenantId);
        Assert.Equal(IpAddress, securityEvent.IpAddress);
    }

    [Fact]
    public async Task SignIn_EmailWithCapitalsAndSpaces_Succeeds()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync("  Ana@Example.com ", SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.Succeeded, result.Status);
    }

    [Fact]
    public async Task SignIn_WrongPassword_ReturnsInvalidCredentialsAndCountsTheFailure()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync(SessionDatabase.Email, WrongPassword, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.InvalidCredentials, result.Status);
        Assert.Null(result.Tokens);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        User user = await verify.Set<User>().SingleAsync();
        Assert.Equal(1, user.FailedLoginCount);
        SecurityEvent securityEvent = await verify.Set<SecurityEvent>().SingleAsync();
        Assert.Equal(SecurityEventType.LoginFailed, securityEvent.EventType);
        Assert.Equal(membership.UserId, securityEvent.UserId);
    }

    [Fact]
    public async Task SignIn_UnknownEmail_ReturnsInvalidCredentials()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync("luis@example.com", SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.InvalidCredentials, result.Status);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        SecurityEvent securityEvent = await verify.Set<SecurityEvent>().SingleAsync();
        Assert.Equal(SecurityEventType.LoginFailed, securityEvent.EventType);
        Assert.Null(securityEvent.UserId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SignIn_BlankEmail_ReturnsInvalidCredentials(string email)
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult result = await signIn.SignInAsync(email, SessionDatabase.Password, IpAddress, CancellationToken.None);
        Assert.Equal(PasswordSignInStatus.InvalidCredentials, result.Status);
    }
}
