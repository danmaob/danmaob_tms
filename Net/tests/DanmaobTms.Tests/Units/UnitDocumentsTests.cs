using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Documents;
using DanmaobTms.Application.Units;
using DanmaobTms.Domain.Documents;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Units;
using DanmaobTms.Tests.Documents;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Units;

public sealed class UnitDocumentsTests
{
    private static UnitDocuments CreateDocuments(TmsDbContext context, Guid tenantId)
    {
        return new UnitDocuments(context, new FixedCurrentTenant(tenantId), DocumentDatabase.CreateService(context, tenantId, DocumentDatabase.DecemberFifteenthAtNoon));
    }

    [Fact]
    public async Task Register_ValidDocument_ReturnsItWithItsStatus()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        Unit unit = await UnitDatabase.SeedUnitAsync(options, membership.TenantId, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        UnitDocuments unitDocuments = CreateDocuments(context, membership.TenantId);
        DocumentInput input = new DocumentInput(ExpiringDocumentType.SctPermit, " PER-1 ", "SICT", null, new DateOnly(2027, 1, 10));
        UnitDocumentsResult result = await unitDocuments.RegisterAsync(unit.Id, input, CancellationToken.None);
        Assert.Equal(UnitCommandStatus.Succeeded, result.Status);
        DocumentExpiry expiry = Assert.Single(result.Documents);
        Assert.Equal(unit.Id, expiry.OwnerId);
        Assert.Equal(DocumentOwnerKind.Unit, expiry.OwnerKind);
        Assert.Equal("PER-1", expiry.Number);
        Assert.Equal(26, expiry.DaysLeft);
        Assert.Equal(DocumentStatus.ExpiringSoon, expiry.Status);
    }

    [Fact]
    public async Task Register_SameTypeAgain_ReplacesThePreviousDocument()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        Unit unit = await UnitDatabase.SeedUnitAsync(options, membership.TenantId, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        UnitDocuments unitDocuments = CreateDocuments(context, membership.TenantId);
        await unitDocuments.RegisterAsync(unit.Id, new DocumentInput(ExpiringDocumentType.CirculationCard, "TC-1", null, null, new DateOnly(2027, 1, 10)), CancellationToken.None);
        UnitDocumentsResult result = await unitDocuments.RegisterAsync(unit.Id, new DocumentInput(ExpiringDocumentType.CirculationCard, "TC-2", null, null, new DateOnly(2028, 1, 10)), CancellationToken.None);
        DocumentExpiry expiry = Assert.Single(result.Documents);
        Assert.Equal("TC-2", expiry.Number);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        int currentCount = await readContext.Set<ExpiringDocument>().CountAsync(candidate => candidate.IsCurrent);
        int documentCount = await readContext.Set<ExpiringDocument>().CountAsync();
        Assert.Equal(1, currentCount);
        Assert.Equal(2, documentCount);
    }

    [Fact]
    public async Task Register_OtherType_KeepsBothDocuments()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        Unit unit = await UnitDatabase.SeedUnitAsync(options, membership.TenantId, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        UnitDocuments unitDocuments = CreateDocuments(context, membership.TenantId);
        await unitDocuments.RegisterAsync(unit.Id, new DocumentInput(ExpiringDocumentType.CirculationCard, "TC-1", null, null, new DateOnly(2027, 1, 10)), CancellationToken.None);
        UnitDocumentsResult result = await unitDocuments.RegisterAsync(unit.Id, new DocumentInput(ExpiringDocumentType.MechanicalInspection, "FM-1", null, null, new DateOnly(2027, 3, 10)), CancellationToken.None);
        Assert.Equal(2, result.Documents.Count);
    }

    [Fact]
    public async Task Register_FederalLicense_ReturnsInvalidDocumentTypeAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        Unit unit = await UnitDatabase.SeedUnitAsync(options, membership.TenantId, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        UnitDocuments unitDocuments = CreateDocuments(context, membership.TenantId);
        UnitDocumentsResult result = await unitDocuments.RegisterAsync(unit.Id, new DocumentInput(ExpiringDocumentType.FederalLicense, "LIC-1", null, null, new DateOnly(2027, 1, 10)), CancellationToken.None);
        Assert.Equal(UnitCommandStatus.InvalidDocumentType, result.Status);
        Assert.Empty(result.Documents);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, membership.TenantId);
        int documentCount = await readContext.Set<ExpiringDocument>().CountAsync();
        Assert.Equal(0, documentCount);
    }

    [Fact]
    public async Task Register_UnknownUnit_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        UnitDocuments unitDocuments = CreateDocuments(context, membership.TenantId);
        UnitDocumentsResult result = await unitDocuments.RegisterAsync(Guid.NewGuid(), new DocumentInput(ExpiringDocumentType.SctPermit, "PER-1", null, null, new DateOnly(2027, 1, 10)), CancellationToken.None);
        Assert.Equal(UnitCommandStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task List_UnitWithoutDocuments_ReturnsAnEmptyList()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        Unit unit = await UnitDatabase.SeedUnitAsync(options, membership.TenantId, "ECO-01");
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        UnitDocuments unitDocuments = CreateDocuments(context, membership.TenantId);
        UnitDocumentsResult result = await unitDocuments.ListAsync(unit.Id, CancellationToken.None);
        Assert.Equal(UnitCommandStatus.Succeeded, result.Status);
        Assert.Empty(result.Documents);
    }

    [Fact]
    public async Task List_UnknownUnit_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        UnitDocuments unitDocuments = CreateDocuments(context, membership.TenantId);
        UnitDocumentsResult result = await unitDocuments.ListAsync(Guid.NewGuid(), CancellationToken.None);
        Assert.Equal(UnitCommandStatus.NotFound, result.Status);
    }
}
