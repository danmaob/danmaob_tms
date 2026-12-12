using System;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Common;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Branches;

public sealed class SeriesAuditTests
{
    private static readonly Guid TenantA = Guid.Parse("7a8b9c0d-1e2f-4a3b-8c4d-5e6f7a8b9c0d");

    [Fact]
    public void NextFolio_IsMarkedAsNotAudited()
    {
        PropertyInfo? property = typeof(DocumentSeries).GetProperty(nameof(DocumentSeries.NextFolio));
        Assert.NotNull(property);
        Assert.NotNull(property.GetCustomAttribute<NotAuditedAttribute>());
    }

    [Fact]
    public async Task Create_NewSeries_AuditsItWithoutTheNextFolio()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await FolioDatabase.SeedBranchAsync(options, TenantA, "Matriz", true);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        DocumentSeries documentSeries = await readContext.Set<DocumentSeries>().SingleAsync(candidate => candidate.DocumentType == DocumentType.Trip);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityId == documentSeries.Id);
        string? newValues = entry.NewValues;
        Assert.Equal(AuditOperation.Created, entry.Operation);
        Assert.NotNull(newValues);
        Assert.DoesNotContain("NextFolio", newValues);
        using JsonDocument document = JsonDocument.Parse(newValues);
        Assert.Equal("V", document.RootElement.GetProperty("Series").GetString());
    }

    [Fact]
    public async Task TakeFolio_SavedSeries_WritesNoAuditEntry()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await FolioDatabase.SeedBranchAsync(options, TenantA, "Matriz", true);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        DocumentSeries documentSeries = await context.Set<DocumentSeries>().SingleAsync(candidate => candidate.DocumentType == DocumentType.Trip);
        documentSeries.TakeFolio();
        await context.SaveChangesAsync();
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        DocumentSeries stored = await readContext.Set<DocumentSeries>().SingleAsync(candidate => candidate.DocumentType == DocumentType.Trip);
        int modifiedCount = await readContext.Set<AuditEntry>().CountAsync(candidate => candidate.EntityName == "DocumentSeries" && candidate.Operation == AuditOperation.Modified);
        Assert.Equal(2L, stored.NextFolio);
        Assert.Equal(0, modifiedCount);
    }

    [Fact]
    public async Task ChangeSeries_SavedSeries_AuditsOnlyTheSeries()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await FolioDatabase.SeedBranchAsync(options, TenantA, "Matriz", true);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        DocumentSeries documentSeries = await context.Set<DocumentSeries>().SingleAsync(candidate => candidate.DocumentType == DocumentType.Trip);
        documentSeries.TakeFolio();
        documentSeries.ChangeSeries("VJ");
        await context.SaveChangesAsync();
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        AuditEntry entry = await readContext.Set<AuditEntry>().SingleAsync(candidate => candidate.EntityName == "DocumentSeries" && candidate.Operation == AuditOperation.Modified);
        string? newValues = entry.NewValues;
        Assert.Equal(documentSeries.Id, entry.EntityId);
        Assert.NotNull(newValues);
        Assert.DoesNotContain("NextFolio", newValues);
        using JsonDocument document = JsonDocument.Parse(newValues);
        Assert.Equal("VJ", document.RootElement.GetProperty("Series").GetString());
    }
}
