using System;
using System.Collections.Generic;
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

public sealed class BranchManagementQueryTests
{
    private static readonly Guid TenantA = Guid.Parse("8b9c0d1e-2f3a-4b4c-9d5e-6f7a8b9c0d1e");

    [Fact]
    public async Task List_ActiveBranches_ReturnsTheMainFirstAndThenByName()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Matriz", true, "OS", "V", "A");
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Leon", false, "OSL", "VL", "FL");
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Celaya", false, "OSC", "VC", "FC");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        IReadOnlyList<BranchSummary> branches = await branchManagement.ListAsync(CancellationToken.None);
        Assert.Equal(3, branches.Count);
        Assert.Equal("Matriz", branches[0].Name);
        Assert.True(branches[0].IsMain);
        Assert.Equal("Celaya", branches[1].Name);
        Assert.Equal("Leon", branches[2].Name);
        Assert.Equal("VL", branches[2].TripSeries);
    }

    [Fact]
    public async Task List_InactiveBranch_IsNotListed()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Matriz", true, "OS", "V", "A");
        Branch branch = await BranchDatabase.SeedBranchAsync(options, TenantA, "Leon", false, "OSL", "VL", "FL");
        await FolioDatabase.DeactivateBranchAsync(options, TenantA, branch.Id);
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        IReadOnlyList<BranchSummary> branches = await branchManagement.ListAsync(CancellationToken.None);
        Assert.Single(branches);
        Assert.Equal("Matriz", branches[0].Name);
    }
}
