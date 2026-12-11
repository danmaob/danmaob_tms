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

public sealed class CompanyManagementValidationTests
{
    private static readonly Guid MissingTenantId = Guid.Parse("4d5e6f7a-8b9c-4d0e-9f1a-2b3c4d5e6f7a");

    [Fact]
    public async Task Update_BlankLegalName_ReturnsInvalidLegalNameAndChangesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyManagement companyManagement = new CompanyManagement(context, new FixedCurrentTenant(membership.TenantId));
        CompanyCommandResult result = await companyManagement.UpdateAsync("   ", "601", "36500", "America/Tijuana", CancellationToken.None);
        Assert.Equal(CompanyCommandStatus.InvalidLegalName, result.Status);
        Assert.Null(result.Company);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        Tenant stored = await readContext.Set<Tenant>().SingleAsync();
        Assert.Equal("Transportes Ana SA de CV", stored.LegalName);
        Assert.Null(stored.TaxRegime);
        Assert.Equal("America/Mexico_City", stored.TimeZoneId);
    }

    [Fact]
    public async Task Update_InvalidTaxRegime_ReturnsInvalidTaxRegimeAndChangesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyManagement companyManagement = new CompanyManagement(context, new FixedCurrentTenant(membership.TenantId));
        CompanyCommandResult result = await companyManagement.UpdateAsync("Transportes Ana Norte SA de CV", "60", "36500", "America/Tijuana", CancellationToken.None);
        Assert.Equal(CompanyCommandStatus.InvalidTaxRegime, result.Status);
        Assert.Null(result.Company);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        Tenant stored = await readContext.Set<Tenant>().SingleAsync();
        Assert.Equal("Transportes Ana SA de CV", stored.LegalName);
        Assert.Null(stored.TaxRegime);
        Assert.Equal("America/Mexico_City", stored.TimeZoneId);
    }

    [Fact]
    public async Task Update_InvalidPostalCode_ReturnsInvalidPostalCodeAndChangesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyManagement companyManagement = new CompanyManagement(context, new FixedCurrentTenant(membership.TenantId));
        CompanyCommandResult result = await companyManagement.UpdateAsync("Transportes Ana Norte SA de CV", "601", "3650", "America/Tijuana", CancellationToken.None);
        Assert.Equal(CompanyCommandStatus.InvalidPostalCode, result.Status);
        Assert.Null(result.Company);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        Tenant stored = await readContext.Set<Tenant>().SingleAsync();
        Assert.Equal("Transportes Ana SA de CV", stored.LegalName);
        Assert.Null(stored.TaxRegime);
        Assert.Equal("America/Mexico_City", stored.TimeZoneId);
    }

    [Fact]
    public async Task Update_UnsupportedTimeZone_ReturnsInvalidTimeZoneAndChangesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyManagement companyManagement = new CompanyManagement(context, new FixedCurrentTenant(membership.TenantId));
        CompanyCommandResult result = await companyManagement.UpdateAsync("Transportes Ana Norte SA de CV", "601", "36500", "Europe/Madrid", CancellationToken.None);
        Assert.Equal(CompanyCommandStatus.InvalidTimeZone, result.Status);
        Assert.Null(result.Company);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        Tenant stored = await readContext.Set<Tenant>().SingleAsync();
        Assert.Equal("Transportes Ana SA de CV", stored.LegalName);
        Assert.Null(stored.TaxRegime);
        Assert.Equal("America/Mexico_City", stored.TimeZoneId);
    }

    [Fact]
    public async Task Update_MissingCompany_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, MissingTenantId);
        CompanyManagement companyManagement = new CompanyManagement(context, new FixedCurrentTenant(MissingTenantId));
        CompanyCommandResult result = await companyManagement.UpdateAsync("Transportes Ana Norte SA de CV", "601", "36500", "America/Tijuana", CancellationToken.None);
        Assert.Equal(CompanyCommandStatus.NotFound, result.Status);
        Assert.Null(result.Company);
    }
}
