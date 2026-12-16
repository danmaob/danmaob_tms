using System;
using System.Threading.Tasks;
using DanmaobTms.Domain.Documents;
using DanmaobTms.Infrastructure.Documents;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Documents;

public static class DocumentDatabase
{
    public static readonly DateTimeOffset DecemberFifteenthAtNoon = new DateTimeOffset(2026, 12, 15, 18, 0, 0, TimeSpan.Zero);

    public static readonly Guid UnitId = Guid.Parse("0f1a2b3c-4d5e-4f6a-9b7c-8d9e0f1a2b3c");

    public static readonly Guid TenantB = Guid.Parse("1a2b3c4d-5e6f-4a7b-8c8d-9e0f1a2b3c4d");

    public static async Task<ExpiringDocument> AddDocumentAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, ExpiringDocumentType documentType, DateOnly expiresOn)
    {
        ExpiringDocument document = new ExpiringDocument(tenantId, DocumentOwnerKind.Unit, UnitId, documentType, "DOC-1", null, null, expiresOn);
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        context.Set<ExpiringDocument>().Add(document);
        await context.SaveChangesAsync();
        return document;
    }

    public static async Task ReplaceAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, Guid documentId)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        ExpiringDocument document = await context.Set<ExpiringDocument>().SingleAsync(candidate => candidate.Id == documentId);
        document.MarkReplaced();
        await context.SaveChangesAsync();
    }

    public static async Task AddPolicyAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, ExpiringDocumentType documentType, int expiringSoonDays, int urgentDays, DispatchRule dispatchRule)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        context.Set<ExpiryPolicy>().Add(new ExpiryPolicy(tenantId, documentType, expiringSoonDays, urgentDays, dispatchRule));
        await context.SaveChangesAsync();
    }

    public static DocumentExpiryService CreateService(TmsDbContext context, Guid tenantId, DateTimeOffset utcNow)
    {
        return new DocumentExpiryService(context, new FixedCurrentTenant(tenantId), new StoppedClock(utcNow));
    }
}
