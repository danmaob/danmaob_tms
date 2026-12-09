using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class PlatformAdminSetupTests
{
    private const string Password = "a strong platform password";

    [Fact]
    public async Task CreateFirst_NoAdministrator_CreatesTheActiveAdministrator()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformAdminSetup setup = new PlatformAdminSetup(context, new PlatformAdminPasswordHasher());
        PlatformAdminSetupStatus status = await setup.CreateFirstAsync("  Root@Example.com ", Password, CancellationToken.None);
        Assert.Equal(PlatformAdminSetupStatus.Created, status);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        PlatformAdmin stored = await verify.Set<PlatformAdmin>().SingleAsync();
        string? passwordHash = stored.PasswordHash;
        Assert.Equal("root@example.com", stored.Email);
        Assert.True(stored.IsActive);
        Assert.NotNull(passwordHash);
        Assert.Equal(PasswordCheck.Succeeded, new PlatformAdminPasswordHasher().VerifyPassword(stored, passwordHash, Password));
    }

    [Fact]
    public async Task CreateFirst_ActiveAdministratorExists_CreatesNothing()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        await PlatformSignInDatabase.SeedAdminAsync(options);
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformAdminSetup setup = new PlatformAdminSetup(context, new PlatformAdminPasswordHasher());
        PlatformAdminSetupStatus status = await setup.CreateFirstAsync("other@example.com", Password, CancellationToken.None);
        Assert.Equal(PlatformAdminSetupStatus.ActiveAdminExists, status);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        int count = await verify.Set<PlatformAdmin>().CountAsync();
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task CreateFirst_OnlyAnInactiveAdministrator_CreatesTheNewOne()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        PlatformAdmin admin = await PlatformSignInDatabase.SeedAdminAsync(options);
        await PlatformSignInDatabase.DeactivateAdminAsync(options, admin.Id);
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformAdminSetup setup = new PlatformAdminSetup(context, new PlatformAdminPasswordHasher());
        PlatformAdminSetupStatus status = await setup.CreateFirstAsync("other@example.com", Password, CancellationToken.None);
        Assert.Equal(PlatformAdminSetupStatus.Created, status);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        int count = await verify.Set<PlatformAdmin>().CountAsync();
        Assert.Equal(2, count);
    }

    [Fact]
    public async Task CreateFirst_InactiveAdministratorWithTheSameEmail_ReturnsEmailTaken()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        PlatformAdmin admin = await PlatformSignInDatabase.SeedAdminAsync(options);
        await PlatformSignInDatabase.DeactivateAdminAsync(options, admin.Id);
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformAdminSetup setup = new PlatformAdminSetup(context, new PlatformAdminPasswordHasher());
        PlatformAdminSetupStatus status = await setup.CreateFirstAsync("ROOT@example.com", Password, CancellationToken.None);
        Assert.Equal(PlatformAdminSetupStatus.EmailTaken, status);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        int count = await verify.Set<PlatformAdmin>().CountAsync();
        Assert.Equal(1, count);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("root.example.com")]
    public async Task CreateFirst_InvalidEmail_CreatesNothing(string email)
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformAdminSetup setup = new PlatformAdminSetup(context, new PlatformAdminPasswordHasher());
        PlatformAdminSetupStatus status = await setup.CreateFirstAsync(email, Password, CancellationToken.None);
        Assert.Equal(PlatformAdminSetupStatus.InvalidEmail, status);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        int count = await verify.Set<PlatformAdmin>().CountAsync();
        Assert.Equal(0, count);
    }

    [Fact]
    public async Task CreateFirst_PasswordOfFifteenCharacters_CreatesNothing()
    {
        DbContextOptions<TmsDbContext> options = PlatformSignInDatabase.CreateOptions();
        using TmsDbContext context = PlatformSignInDatabase.CreateContext(options);
        PlatformAdminSetup setup = new PlatformAdminSetup(context, new PlatformAdminPasswordHasher());
        PlatformAdminSetupStatus status = await setup.CreateFirstAsync("root@example.com", "short-password1", CancellationToken.None);
        Assert.Equal(PlatformAdminSetupStatus.InvalidPassword, status);
        using TmsDbContext verify = PlatformSignInDatabase.CreateContext(options);
        int count = await verify.Set<PlatformAdmin>().CountAsync();
        Assert.Equal(0, count);
    }
}
