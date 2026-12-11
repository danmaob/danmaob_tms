using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Companies;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Companies;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Companies;

public sealed class CompanyManagementQueryTests
{
    private static readonly Guid MissingTenantId = Guid.Parse("4d5e6f7a-8b9c-4d0e-9f1a-2b3c4d5e6f7a");

    [Fact]
    public async Task Get_ActiveCompany_ReturnsItsProfile()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyManagement companyManagement = new CompanyManagement(context, new FixedCurrentTenant(membership.TenantId));
        CompanyProfile? company = await companyManagement.GetAsync(CancellationToken.None);
        Assert.NotNull(company);
        Assert.Equal(membership.TenantId, company.Id);
        Assert.Equal("TAN010101AB1", company.Rfc);
        Assert.Equal("Transportes Ana SA de CV", company.LegalName);
        Assert.Null(company.TaxRegime);
        Assert.Null(company.FiscalPostalCode);
        Assert.Equal("America/Mexico_City", company.TimeZoneId);
    }

    [Fact]
    public async Task Get_InactiveCompany_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await SessionDatabase.DeactivateTenantAsync(options, membership.TenantId);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyManagement companyManagement = new CompanyManagement(context, new FixedCurrentTenant(membership.TenantId));
        CompanyProfile? company = await companyManagement.GetAsync(CancellationToken.None);
        Assert.Null(company);
    }

    [Fact]
    public async Task Get_MissingCompany_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, MissingTenantId);
        CompanyManagement companyManagement = new CompanyManagement(context, new FixedCurrentTenant(MissingTenantId));
        CompanyProfile? company = await companyManagement.GetAsync(CancellationToken.None);
        Assert.Null(company);
    }
}
