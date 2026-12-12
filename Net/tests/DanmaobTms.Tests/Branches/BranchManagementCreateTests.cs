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

public sealed class BranchManagementCreateTests
{
    private static readonly Guid TenantA = Guid.Parse("8b9c0d1e-2f3a-4b4c-9d5e-6f7a8b9c0d1e");

    [Fact]
    public async Task Create_ValidInput_SavesTheBranchAndItsSeries()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Matriz", true, "OS", "V", "A");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.CreateAsync(BranchDatabase.CreateInput(" Leon ", "osl", "VL", "FL"), CancellationToken.None);
        BranchSummary? branch = result.Branch;
        Assert.Equal(BranchCommandStatus.Succeeded, result.Status);
        Assert.NotNull(branch);
        Assert.Equal("Leon", branch.Name);
        Assert.False(branch.IsMain);
        Assert.Equal("OSL", branch.ServiceOrderSeries);
        Guid branchId = branch.Id;
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int seriesCount = await readContext.Set<DocumentSeries>().CountAsync(candidate => candidate.BranchId == branchId && candidate.NextFolio == 1);
        Assert.Equal(3, seriesCount);
    }

    [Fact]
    public async Task Create_NameOfAnActiveBranch_ReturnsNameTakenAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Matriz", true, "OS", "V", "A");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.CreateAsync(BranchDatabase.CreateInput("Matriz", "OSL", "VL", "FL"), CancellationToken.None);
        Assert.Equal(BranchCommandStatus.NameTaken, result.Status);
        Assert.Null(result.Branch);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int branchCount = await readContext.Set<Branch>().CountAsync();
        Assert.Equal(1, branchCount);
    }

    [Fact]
    public async Task Create_SeriesOfAnotherBranch_ReturnsSeriesTaken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Matriz", true, "OS", "V", "A");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.CreateAsync(BranchDatabase.CreateInput("Leon", "OSL", "V", "FL"), CancellationToken.None);
        Assert.Equal(BranchCommandStatus.SeriesTaken, result.Status);
        Assert.Null(result.Branch);
    }

    [Fact]
    public async Task Create_InvalidSeries_ReturnsInvalidSeriesAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Matriz", true, "OS", "V", "A");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.CreateAsync(BranchDatabase.CreateInput("Leon", "OSL", "V-L", "FL"), CancellationToken.None);
        Assert.Equal(BranchCommandStatus.InvalidSeries, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        int branchCount = await readContext.Set<Branch>().CountAsync();
        Assert.Equal(1, branchCount);
    }
}
