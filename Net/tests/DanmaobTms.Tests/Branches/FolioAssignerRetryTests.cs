using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Branches;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Infrastructure.Branches;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Xunit;

namespace DanmaobTms.Tests.Branches;

public sealed class FolioAssignerRetryTests
{
    private static readonly Guid TenantA = Guid.Parse("7a8b9c0d-1e2f-4a3b-8c4d-5e6f7a8b9c0d");

    [Fact]
    public async Task TakeAsync_AnotherSaveTookTheFolio_RetriesWithTheNextFolio()
    {
        InMemoryDatabaseRoot databaseRoot = new InMemoryDatabaseRoot();
        string databaseName = Guid.NewGuid().ToString();
        DbContextOptions<TmsDbContext> plainOptions = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(databaseName, databaseRoot).Options;
        Branch branch = await FolioDatabase.SeedBranchAsync(plainOptions, TenantA, "Matriz", true);
        FolioConflictInterceptor interceptor = new FolioConflictInterceptor(plainOptions, TenantA, 1);
        DbContextOptions<TmsDbContext> conflictOptions = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(databaseName, databaseRoot).AddInterceptors(interceptor).Options;
        using TmsDbContext context = RoleDatabase.CreateContext(conflictOptions, TenantA);
        FolioAssigner folioAssigner = new FolioAssigner(context);
        FolioResult? result = await folioAssigner.TakeAsync(branch.Id, DocumentType.Trip, CancellationToken.None);
        using TmsDbContext readContext = RoleDatabase.CreateContext(plainOptions, TenantA);
        DocumentSeries stored = await readContext.Set<DocumentSeries>().SingleAsync(candidate => candidate.DocumentType == DocumentType.Trip);
        Assert.Equal(1, interceptor.Conflicts);
        Assert.NotNull(result);
        Assert.Equal(2L, result.Folio);
        Assert.Equal(3L, stored.NextFolio);
    }

    [Fact]
    public async Task TakeAsync_ConflictInEveryAttempt_ThrowsDbUpdateConcurrencyException()
    {
        InMemoryDatabaseRoot databaseRoot = new InMemoryDatabaseRoot();
        string databaseName = Guid.NewGuid().ToString();
        DbContextOptions<TmsDbContext> plainOptions = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(databaseName, databaseRoot).Options;
        Branch branch = await FolioDatabase.SeedBranchAsync(plainOptions, TenantA, "Matriz", true);
        FolioConflictInterceptor interceptor = new FolioConflictInterceptor(plainOptions, TenantA, FolioAssigner.MaxAttempts);
        DbContextOptions<TmsDbContext> conflictOptions = new DbContextOptionsBuilder<TmsDbContext>().UseInMemoryDatabase(databaseName, databaseRoot).AddInterceptors(interceptor).Options;
        using TmsDbContext context = RoleDatabase.CreateContext(conflictOptions, TenantA);
        FolioAssigner folioAssigner = new FolioAssigner(context);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => folioAssigner.TakeAsync(branch.Id, DocumentType.Trip, CancellationToken.None));
        Assert.Equal(3, interceptor.Conflicts);
    }
}
