using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Companies;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Companies;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Companies;

public sealed class CompanyManagementUpdateTests
{
    [Fact]
    public async Task Update_ValidData_SavesTheProfile()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyManagement companyManagement = new CompanyManagement(context, new FixedCurrentTenant(membership.TenantId));
        CompanyCommandResult result = await companyManagement.UpdateAsync("  Transportes Ana Norte SA de CV  ", "601", "36500", "America/Tijuana", CancellationToken.None);
        CompanyProfile? company = result.Company;
        Assert.Equal(CompanyCommandStatus.Succeeded, result.Status);
        Assert.NotNull(company);
        Assert.Equal("Transportes Ana Norte SA de CV", company.LegalName);
        Assert.Equal("TAN010101AB1", company.Rfc);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        Tenant stored = await readContext.Set<Tenant>().SingleAsync();
        Assert.Equal("Transportes Ana Norte SA de CV", stored.LegalName);
        Assert.Equal("601", stored.TaxRegime);
        Assert.Equal("36500", stored.FiscalPostalCode);
        Assert.Equal("America/Tijuana", stored.TimeZoneId);
    }

    [Fact]
    public async Task Update_ValidData_AuditsTheChange()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyManagement companyManagement = new CompanyManagement(context, new FixedCurrentTenant(membership.TenantId));
        await companyManagement.UpdateAsync("Transportes Ana SA de CV", "601", "36500", "America/Tijuana", CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityName == "Tenant" && candidate.Operation == AuditOperation.Modified);
        string? newValues = entry.NewValues;
        Assert.Equal(membership.TenantId, entry.EntityId);
        Assert.NotNull(newValues);
        using JsonDocument document = JsonDocument.Parse(newValues);
        JsonElement root = document.RootElement;
        Assert.Equal("601", root.GetProperty("TaxRegime").GetString());
        Assert.Equal("36500", root.GetProperty("FiscalPostalCode").GetString());
        Assert.Equal("America/Tijuana", root.GetProperty("TimeZoneId").GetString());
        Assert.DoesNotContain("LegalName", newValues);
    }
}
