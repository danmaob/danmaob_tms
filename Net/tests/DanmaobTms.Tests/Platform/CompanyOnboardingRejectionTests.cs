using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using DanmaobTms.Tests.Api;
using DanmaobTms.Tests.Authorization;
using DanmaobTms.Tests.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class CompanyOnboardingRejectionTests
{
    private static readonly Guid AdminA = Guid.Parse("5c6d7e8f-9a0b-4c1d-8e2f-3a4b5c6d7e8f");

    [Fact]
    public async Task CreateAsync_InvalidRfc_SavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput("TLE0101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "luis@example.com", "Luis Leon"), null, CancellationToken.None);
        int tenantCount = await context.Set<Tenant>().CountAsync();
        Assert.Equal(CompanyOnboardingStatus.InvalidRfc, result.Status);
        Assert.Equal(Guid.Empty, result.TenantId);
        Assert.Equal(0, tenantCount);
        Assert.Equal(0, passwordReset.RequestCount);
    }

    [Fact]
    public async Task CreateAsync_RfcOfAnActiveCompany_ReturnsRfcTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput("tan010101ab1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "luis@example.com", "Luis Leon"), null, CancellationToken.None);
        int tenantCount = await context.Set<Tenant>().CountAsync();
        Assert.Equal(CompanyOnboardingStatus.RfcTaken, result.Status);
        Assert.Equal(1, tenantCount);
        Assert.Equal(0, passwordReset.RequestCount);
    }

    [Fact]
    public async Task CreateAsync_RegisteredEmail_ReturnsEmailTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", " ANA@example.com", "Ana Leon"), null, CancellationToken.None);
        int tenantCount = await context.Set<Tenant>().CountAsync();
        Assert.Equal(CompanyOnboardingStatus.EmailTaken, result.Status);
        Assert.Equal(1, tenantCount);
        Assert.Equal(0, passwordReset.RequestCount);
    }

    [Fact]
    public async Task CreateAsync_WithoutPlatformAdministrator_ThrowsInvalidOperationException()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(null), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingInput input = new CompanyOnboardingInput("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "luis@example.com", "Luis Leon");
        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(() => onboarding.CreateAsync(input, null, CancellationToken.None));
        Assert.Equal("A company onboarding requires a platform administrator.", exception.Message);
    }
}
