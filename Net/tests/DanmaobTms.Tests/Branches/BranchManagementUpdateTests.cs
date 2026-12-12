using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Branches;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Infrastructure.Branches;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Branches;

public sealed class BranchManagementUpdateTests
{
    private static readonly Guid TenantA = Guid.Parse("8b9c0d1e-2f3a-4b4c-9d5e-6f7a8b9c0d1e");

    [Fact]
    public async Task Update_ValidInput_ChangesTheBranchAndKeepsTheNextFolio()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Branch branch = await BranchDatabase.SeedBranchAsync(options, TenantA, "Leon", false, "OSL", "VL", "FL");
        using TmsDbContext folioContext = RoleDatabase.CreateContext(options, TenantA);
        FolioAssigner folioAssigner = new FolioAssigner(folioContext);
        await folioAssigner.TakeAsync(branch.Id, DocumentType.Trip, CancellationToken.None);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.UpdateAsync(branch.Id, BranchDatabase.CreateInput("Leon Norte", "OSL", "VN", "FL") with { PostalCode = "37500" }, CancellationToken.None);
        Assert.Equal(BranchCommandStatus.Succeeded, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Branch stored = await readContext.Set<Branch>().SingleAsync(candidate => candidate.Id == branch.Id);
        DocumentSeries tripSeries = await readContext.Set<DocumentSeries>().SingleAsync(candidate => candidate.BranchId == branch.Id && candidate.DocumentType == DocumentType.Trip);
        Assert.Equal("Leon Norte", stored.Name);
        Assert.Equal("37500", stored.PostalCode);
        Assert.Equal("VN", tripSeries.Series);
        Assert.Equal(2L, tripSeries.NextFolio);
    }

    [Fact]
    public async Task Update_SameName_IsAccepted()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Branch branch = await BranchDatabase.SeedBranchAsync(options, TenantA, "Leon", false, "OSL", "VL", "FL");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.UpdateAsync(branch.Id, BranchDatabase.CreateInput("Leon", "OSL", "VL", "FL") with { Street = "Av Juarez" }, CancellationToken.None);
        BranchSummary? summary = result.Branch;
        Assert.Equal(BranchCommandStatus.Succeeded, result.Status);
        Assert.NotNull(summary);
        Assert.Equal("Av Juarez", summary.Street);
    }

    [Fact]
    public async Task Update_NameOfAnotherBranch_ReturnsNameTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Matriz", true, "OS", "V", "A");
        Branch branch = await BranchDatabase.SeedBranchAsync(options, TenantA, "Leon", false, "OSL", "VL", "FL");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.UpdateAsync(branch.Id, BranchDatabase.CreateInput("Matriz", "OSL", "VL", "FL"), CancellationToken.None);
        Assert.Equal(BranchCommandStatus.NameTaken, result.Status);
        Assert.Null(result.Branch);
    }

    [Fact]
    public async Task Update_SeriesOfAnotherBranch_ReturnsSeriesTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Matriz", true, "OS", "V", "A");
        Branch branch = await BranchDatabase.SeedBranchAsync(options, TenantA, "Leon", false, "OSL", "VL", "FL");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.UpdateAsync(branch.Id, BranchDatabase.CreateInput("Leon", "OSL", "VL", "A"), CancellationToken.None);
        Assert.Equal(BranchCommandStatus.SeriesTaken, result.Status);
        Assert.Null(result.Branch);
    }

    [Fact]
    public async Task Update_InactiveBranch_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Branch branch = await BranchDatabase.SeedBranchAsync(options, TenantA, "Leon", false, "OSL", "VL", "FL");
        await FolioDatabase.DeactivateBranchAsync(options, TenantA, branch.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.UpdateAsync(branch.Id, BranchDatabase.CreateInput("Leon", "OSL", "VL", "FL"), CancellationToken.None);
        Assert.Equal(BranchCommandStatus.NotFound, result.Status);
        Assert.Null(result.Branch);
    }

    [Fact]
    public async Task Update_BranchWithoutInvoiceSeries_CreatesIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Branch branch = await FolioDatabase.SeedBranchAsync(options, TenantA, "Leon", false);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.UpdateAsync(branch.Id, BranchDatabase.CreateInput("Leon", "OS", "V", "FL"), CancellationToken.None);
        BranchSummary? summary = result.Branch;
        Assert.Equal(BranchCommandStatus.Succeeded, result.Status);
        Assert.NotNull(summary);
        Assert.Equal("FL", summary.InvoiceSeries);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int seriesCount = await readContext.Set<DocumentSeries>().CountAsync(candidate => candidate.BranchId == branch.Id);
        Assert.Equal(3, seriesCount);
    }
}
