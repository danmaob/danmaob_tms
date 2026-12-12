using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Branches;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Infrastructure.Branches;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Branches;

public sealed class FolioAssignerTests
{
    private static readonly Guid TenantA = Guid.Parse("7a8b9c0d-1e2f-4a3b-8c4d-5e6f7a8b9c0d");

    [Fact]
    public async Task TakeAsync_TwoTimes_ReturnsConsecutiveFolios()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Branch branch = await FolioDatabase.SeedBranchAsync(options, TenantA, "Matriz", true);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        FolioAssigner folioAssigner = new FolioAssigner(context);
        FolioResult? firstResult = await folioAssigner.TakeAsync(branch.Id, DocumentType.Trip, CancellationToken.None);
        FolioResult? secondResult = await folioAssigner.TakeAsync(branch.Id, DocumentType.Trip, CancellationToken.None);
        Assert.NotNull(firstResult);
        Assert.NotNull(secondResult);
        Assert.Equal("V", firstResult.Series);
        Assert.Equal(1L, firstResult.Folio);
        Assert.Equal(2L, secondResult.Folio);
    }

    [Fact]
    public async Task TakeAsync_EachType_HasItsOwnFolios()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Branch branch = await FolioDatabase.SeedBranchAsync(options, TenantA, "Matriz", true);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        FolioAssigner folioAssigner = new FolioAssigner(context);
        FolioResult? tripResult = await folioAssigner.TakeAsync(branch.Id, DocumentType.Trip, CancellationToken.None);
        FolioResult? orderResult = await folioAssigner.TakeAsync(branch.Id, DocumentType.ServiceOrder, CancellationToken.None);
        Assert.NotNull(tripResult);
        Assert.NotNull(orderResult);
        Assert.Equal(1L, tripResult.Folio);
        Assert.Equal("OS", orderResult.Series);
        Assert.Equal(1L, orderResult.Folio);
    }

    [Fact]
    public async Task TakeAsync_TypeWithoutSeries_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Branch branch = await FolioDatabase.SeedBranchAsync(options, TenantA, "Matriz", true);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        FolioAssigner folioAssigner = new FolioAssigner(context);
        FolioResult? result = await folioAssigner.TakeAsync(branch.Id, DocumentType.Invoice, CancellationToken.None);
        Assert.Null(result);
    }

    [Fact]
    public async Task TakeAsync_InactiveBranch_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Branch branch = await FolioDatabase.SeedBranchAsync(options, TenantA, "Leon", false);
        await FolioDatabase.DeactivateBranchAsync(options, TenantA, branch.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        FolioAssigner folioAssigner = new FolioAssigner(context);
        FolioResult? result = await folioAssigner.TakeAsync(branch.Id, DocumentType.Trip, CancellationToken.None);
        Assert.Null(result);
    }

    [Fact]
    public async Task TakeAsync_MissingBranch_ReturnsNull()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await FolioDatabase.SeedBranchAsync(options, TenantA, "Matriz", true);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        FolioAssigner folioAssigner = new FolioAssigner(context);
        FolioResult? result = await folioAssigner.TakeAsync(Guid.NewGuid(), DocumentType.Trip, CancellationToken.None);
        Assert.Null(result);
    }
}
