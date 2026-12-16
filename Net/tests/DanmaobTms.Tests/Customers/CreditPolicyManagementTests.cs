using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Customers;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Infrastructure.Customers;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Customers;

public sealed class CreditPolicyManagementTests
{
    private static readonly Guid TenantA = Guid.Parse("6c7d8e9f-0a1b-4c2d-9e3f-5a6b7c8d9e0f");

    [Fact]
    public async Task Get_CompanyWithoutPolicy_ReturnsThirtyDays()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CreditPolicyManagement creditPolicyManagement = new CreditPolicyManagement(context, new FixedCurrentTenant(TenantA));
        CreditPolicySettings settings = await creditPolicyManagement.GetAsync(CancellationToken.None);
        Assert.Equal(30, settings.DefaultCreditDays);
    }

    [Fact]
    public async Task Update_CompanyWithoutPolicy_CreatesIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CreditPolicyManagement creditPolicyManagement = new CreditPolicyManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandStatus status = await creditPolicyManagement.UpdateAsync(45, CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.Succeeded, status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        CreditPolicy stored = await readContext.Set<CreditPolicy>().SingleAsync();
        Assert.Equal(45, stored.DefaultCreditDays);
    }

    [Fact]
    public async Task Update_ExistingPolicy_ChangesItsDays()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await CustomerDatabase.SeedPolicyAsync(options, TenantA, 45);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CreditPolicyManagement creditPolicyManagement = new CreditPolicyManagement(context, new FixedCurrentTenant(TenantA));
        await creditPolicyManagement.UpdateAsync(0, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        CreditPolicy stored = await readContext.Set<CreditPolicy>().SingleAsync();
        Assert.Equal(0, stored.DefaultCreditDays);
    }

    [Fact]
    public async Task Update_DaysOutOfRange_ReturnsInvalidCreditDaysAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        CreditPolicyManagement creditPolicyManagement = new CreditPolicyManagement(context, new FixedCurrentTenant(TenantA));
        CustomerCommandStatus status = await creditPolicyManagement.UpdateAsync(366, CancellationToken.None);
        Assert.Equal(CustomerCommandStatus.InvalidCreditDays, status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int policyCount = await readContext.Set<CreditPolicy>().CountAsync();
        Assert.Equal(0, policyCount);
    }
}
