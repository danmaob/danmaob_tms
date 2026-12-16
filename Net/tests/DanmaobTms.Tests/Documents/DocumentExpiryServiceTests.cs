using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Documents;
using DanmaobTms.Domain.Documents;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Documents;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Documents;

public sealed class DocumentExpiryServiceTests
{
    [Fact]
    public async Task ListCurrent_DocumentWithinTheDefaultWarning_IsExpiringSoon()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        ExpiringDocument document = await DocumentDatabase.AddDocumentAsync(options, membership.TenantId, ExpiringDocumentType.SctPermit, new DateOnly(2027, 1, 10));
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        DocumentExpiryService service = DocumentDatabase.CreateService(context, membership.TenantId, DocumentDatabase.DecemberFifteenthAtNoon);
        IReadOnlyList<DocumentExpiry> expiries = await service.ListCurrentAsync(CancellationToken.None);
        DocumentExpiry expiry = Assert.Single(expiries);
        Assert.Equal(document.Id, expiry.DocumentId);
        Assert.Equal(DocumentOwnerKind.Unit, expiry.OwnerKind);
        Assert.Equal(DocumentDatabase.UnitId, expiry.OwnerId);
        Assert.Equal(26, expiry.DaysLeft);
        Assert.Equal(DocumentStatus.ExpiringSoon, expiry.Status);
        Assert.Equal(DispatchRule.Block, expiry.DispatchRule);
    }

    [Fact]
    public async Task ListCurrent_TypeWithAPolicy_UsesThePolicyOfTheCompany()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await DocumentDatabase.AddPolicyAsync(options, membership.TenantId, ExpiringDocumentType.SctPermit, 60, 15, DispatchRule.Warn);
        await DocumentDatabase.AddDocumentAsync(options, membership.TenantId, ExpiringDocumentType.SctPermit, new DateOnly(2027, 1, 25));
        await DocumentDatabase.AddDocumentAsync(options, membership.TenantId, ExpiringDocumentType.CirculationCard, new DateOnly(2027, 1, 26));
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        DocumentExpiryService service = DocumentDatabase.CreateService(context, membership.TenantId, DocumentDatabase.DecemberFifteenthAtNoon);
        IReadOnlyList<DocumentExpiry> expiries = await service.ListCurrentAsync(CancellationToken.None);
        Assert.Equal(2, expiries.Count);
        Assert.Equal(ExpiringDocumentType.SctPermit, expiries[0].DocumentType);
        Assert.Equal(DocumentStatus.ExpiringSoon, expiries[0].Status);
        Assert.Equal(DispatchRule.Warn, expiries[0].DispatchRule);
        Assert.Equal(ExpiringDocumentType.CirculationCard, expiries[1].DocumentType);
        Assert.Equal(DocumentStatus.Valid, expiries[1].Status);
        Assert.Equal(DispatchRule.Block, expiries[1].DispatchRule);
    }

    [Fact]
    public async Task ListCurrent_ExpiryDay_IsUrgentAndTheDayAfterIsExpired()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await DocumentDatabase.AddDocumentAsync(options, membership.TenantId, ExpiringDocumentType.SctPermit, new DateOnly(2026, 12, 15));
        await DocumentDatabase.AddDocumentAsync(options, membership.TenantId, ExpiringDocumentType.CirculationCard, new DateOnly(2026, 12, 14));
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        DocumentExpiryService service = DocumentDatabase.CreateService(context, membership.TenantId, DocumentDatabase.DecemberFifteenthAtNoon);
        IReadOnlyList<DocumentExpiry> expiries = await service.ListCurrentAsync(CancellationToken.None);
        Assert.Equal(2, expiries.Count);
        Assert.Equal(-1, expiries[0].DaysLeft);
        Assert.Equal(DocumentStatus.Expired, expiries[0].Status);
        Assert.Equal(0, expiries[1].DaysLeft);
        Assert.Equal(DocumentStatus.Urgent, expiries[1].Status);
    }

    [Fact]
    public async Task ListCurrent_LateNightInTheCompany_UsesTheDateOfTheCompany()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await DocumentDatabase.AddDocumentAsync(options, membership.TenantId, ExpiringDocumentType.SctPermit, new DateOnly(2026, 12, 15));
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        DocumentExpiryService service = DocumentDatabase.CreateService(context, membership.TenantId, new DateTimeOffset(2026, 12, 16, 5, 30, 0, TimeSpan.Zero));
        IReadOnlyList<DocumentExpiry> expiries = await service.ListCurrentAsync(CancellationToken.None);
        DocumentExpiry expiry = Assert.Single(expiries);
        Assert.Equal(0, expiry.DaysLeft);
        Assert.Equal(DocumentStatus.Urgent, expiry.Status);
    }

    [Fact]
    public async Task ListCurrent_ReplacedDocument_IsNotListed()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        ExpiringDocument replaced = await DocumentDatabase.AddDocumentAsync(options, membership.TenantId, ExpiringDocumentType.SctPermit, new DateOnly(2026, 12, 20));
        ExpiringDocument renewal = await DocumentDatabase.AddDocumentAsync(options, membership.TenantId, ExpiringDocumentType.SctPermit, new DateOnly(2027, 12, 20));
        await DocumentDatabase.ReplaceAsync(options, membership.TenantId, replaced.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        DocumentExpiryService service = DocumentDatabase.CreateService(context, membership.TenantId, DocumentDatabase.DecemberFifteenthAtNoon);
        IReadOnlyList<DocumentExpiry> expiries = await service.ListCurrentAsync(CancellationToken.None);
        DocumentExpiry expiry = Assert.Single(expiries);
        Assert.Equal(renewal.Id, expiry.DocumentId);
        Assert.Equal(DocumentStatus.Valid, expiry.Status);
    }

    [Fact]
    public async Task ListCurrent_DocumentOfAnotherCompany_IsNotListed()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await DocumentDatabase.AddDocumentAsync(options, DocumentDatabase.TenantB, ExpiringDocumentType.SctPermit, new DateOnly(2026, 12, 20));
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        DocumentExpiryService service = DocumentDatabase.CreateService(context, membership.TenantId, DocumentDatabase.DecemberFifteenthAtNoon);
        IReadOnlyList<DocumentExpiry> expiries = await service.ListCurrentAsync(CancellationToken.None);
        Assert.Empty(expiries);
    }

    [Fact]
    public async Task GetPolicy_TypeWithoutPolicy_ReturnsTheDefaults()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        DocumentExpiryService service = DocumentDatabase.CreateService(context, membership.TenantId, DocumentDatabase.DecemberFifteenthAtNoon);
        ExpiryPolicySettings settings = await service.GetPolicyAsync(ExpiringDocumentType.FederalLicense, CancellationToken.None);
        Assert.Equal(ExpiringDocumentType.FederalLicense, settings.DocumentType);
        Assert.Equal(30, settings.ExpiringSoonDays);
        Assert.Equal(7, settings.UrgentDays);
        Assert.Equal(DispatchRule.Block, settings.DispatchRule);
    }

    [Fact]
    public async Task GetPolicy_TypeWithPolicy_ReturnsThePolicyOfTheCompany()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await DocumentDatabase.AddPolicyAsync(options, membership.TenantId, ExpiringDocumentType.FederalLicense, 45, 10, DispatchRule.Warn);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        DocumentExpiryService service = DocumentDatabase.CreateService(context, membership.TenantId, DocumentDatabase.DecemberFifteenthAtNoon);
        ExpiryPolicySettings settings = await service.GetPolicyAsync(ExpiringDocumentType.FederalLicense, CancellationToken.None);
        Assert.Equal(45, settings.ExpiringSoonDays);
        Assert.Equal(10, settings.UrgentDays);
        Assert.Equal(DispatchRule.Warn, settings.DispatchRule);
    }
}
