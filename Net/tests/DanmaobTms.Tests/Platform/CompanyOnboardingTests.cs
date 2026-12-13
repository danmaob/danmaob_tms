using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using DanmaobTms.Tests.Api;
using DanmaobTms.Tests.Authorization;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class CompanyOnboardingTests
{
    private static readonly Guid AdminA = Guid.Parse("5c6d7e8f-9a0b-4c1d-8e2f-3a4b5c6d7e8f");

    [Fact]
    public async Task CreateAsync_ValidData_CreatesTheCompanyAndItsAdministrator()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput(" tle010101ab1 ", "Transportes Leon SA de CV", "37000", "osl", "VL", "FL", " Ana@Example.com ", "Ana Leon"), null, CancellationToken.None);
        using TmsDbContext readContext = SessionDatabase.CreateContext(options);
        Tenant tenant = await readContext.Set<Tenant>().SingleAsync();
        User user = await readContext.Set<User>().SingleAsync();
        CustomerAccount account = await readContext.Set<CustomerAccount>().SingleAsync();
        Assert.Equal(CompanyOnboardingStatus.Succeeded, result.Status);
        Assert.Equal(tenant.Id, result.TenantId);
        Assert.Equal("TLE010101AB1", tenant.Rfc);
        Assert.Equal(account.Id, tenant.CustomerAccountId);
        Assert.Equal("Transportes Leon SA de CV", account.Name);
        Assert.Equal("ana@example.com", user.Email);
        Assert.Null(user.PasswordHash);
    }

    [Fact]
    public async Task CreateAsync_ValidData_AssignsTheAdministratorRole()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput(" tle010101ab1 ", "Transportes Leon SA de CV", "37000", "osl", "VL", "FL", " Ana@Example.com ", "Ana Leon"), null, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, result.TenantId);
        TenantMembership membership = await readContext.Set<TenantMembership>().SingleAsync();
        Role administratorRole = await readContext.Set<Role>().SingleAsync(candidate => candidate.IsSystem);
        MembershipRole assignment = await readContext.Set<MembershipRole>().SingleAsync();
        Assert.Equal(RoleTemplates.AdministratorName, administratorRole.Name);
        Assert.Equal(membership.Id, assignment.MembershipId);
        Assert.Equal(administratorRole.Id, assignment.RoleId);
    }

    [Fact]
    public async Task CreateAsync_ValidData_CreatesTheTemplateRolesWithTheirPermissions()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput(" tle010101ab1 ", "Transportes Leon SA de CV", "37000", "osl", "VL", "FL", " Ana@Example.com ", "Ana Leon"), null, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, result.TenantId);
        List<Role> roles = await readContext.Set<Role>().ToListAsync();
        Role billingRole = await readContext.Set<Role>().SingleAsync(candidate => candidate.Name == RoleTemplates.BillingName);
        Guid billingRoleId = billingRole.Id;
        List<RolePermission> billingPermissions = await readContext.Set<RolePermission>().Where(candidate => candidate.RoleId == billingRoleId).ToListAsync();
        Assert.Equal(7, roles.Count);
        Assert.Equal(11, billingPermissions.Count);
        Assert.Contains(billingPermissions, candidate => candidate.Permission == Permissions.InvoicesCancel);
    }

    [Fact]
    public async Task CreateAsync_ValidData_CreatesTheMainBranchWithItsSeries()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput(" tle010101ab1 ", "Transportes Leon SA de CV", "37000", "osl", "VL", "FL", " Ana@Example.com ", "Ana Leon"), null, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, result.TenantId);
        Branch branch = await readContext.Set<Branch>().SingleAsync();
        DocumentSeries serviceOrderSeries = await readContext.Set<DocumentSeries>().SingleAsync(candidate => candidate.DocumentType == DocumentType.ServiceOrder);
        int seriesCount = await readContext.Set<DocumentSeries>().CountAsync();
        Assert.Equal("Matriz", branch.Name);
        Assert.True(branch.IsMain);
        Assert.Equal("37000", branch.PostalCode);
        Assert.Equal(3, seriesCount);
        Assert.Equal("OSL", serviceOrderSeries.Series);
        Assert.Equal(1L, serviceOrderSeries.NextFolio);
    }

    [Fact]
    public async Task CreateAsync_ValidData_RecordsThePlatformAuditWithTheAdministrator()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput(" tle010101ab1 ", "Transportes Leon SA de CV", "37000", "osl", "VL", "FL", " Ana@Example.com ", "Ana Leon"), null, CancellationToken.None);
        using TmsDbContext readContext = SessionDatabase.CreateContext(options);
        PlatformAuditEntry entry = await readContext.Set<PlatformAuditEntry>().SingleAsync();
        Assert.Equal(AdminA, entry.PlatformAdminId);
        Assert.Equal("Tenant", entry.EntityName);
        Assert.Equal(result.TenantId, entry.EntityId);
        Assert.Equal(AuditOperation.Created, entry.Operation);
        Assert.Equal(SessionDatabase.Now, entry.OccurredAt);
        Assert.Contains("TLE010101AB1", entry.NewValues);
        Assert.Contains("ana@example.com", entry.NewValues);
    }

    [Fact]
    public async Task CreateAsync_ValidData_RecordsTheCompanyAuditAsTheSystem()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput(" tle010101ab1 ", "Transportes Leon SA de CV", "37000", "osl", "VL", "FL", " Ana@Example.com ", "Ana Leon"), null, CancellationToken.None);
        using TmsDbContext readContext = SessionDatabase.CreateContext(options);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityName == "Branch");
        Assert.Equal(result.TenantId, entry.TenantId);
        Assert.Null(entry.UserId);
    }

    [Fact]
    public async Task CreateAsync_ValidData_SendsThePasswordLinkToTheAdministrator()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        FakePasswordReset passwordReset = new FakePasswordReset(PasswordResetStatus.Succeeded);
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, new StoppedClock(SessionDatabase.Now));
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput(" tle010101ab1 ", "Transportes Leon SA de CV", "37000", "osl", "VL", "FL", " Ana@Example.com ", "Ana Leon"), "203.0.113.9", CancellationToken.None);
        Assert.Equal(CompanyOnboardingStatus.Succeeded, result.Status);
        Assert.Equal(1, passwordReset.RequestCount);
        Assert.Equal("ana@example.com", passwordReset.RequestedEmail);
    }
}
