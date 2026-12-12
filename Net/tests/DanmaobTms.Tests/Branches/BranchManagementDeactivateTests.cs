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

public sealed class BranchManagementDeactivateTests
{
    private static readonly Guid TenantA = Guid.Parse("8b9c0d1e-2f3a-4b4c-9d5e-6f7a8b9c0d1e");

    [Fact]
    public async Task Deactivate_SecondaryBranch_DeactivatesIt()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Branch branch = await BranchDatabase.SeedBranchAsync(options, TenantA, "Leon", false, "OSL", "VL", "FL");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.DeactivateAsync(branch.Id, CancellationToken.None);
        Assert.Equal(BranchCommandStatus.Succeeded, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Branch stored = await readContext.Set<Branch>().SingleAsync(candidate => candidate.Id == branch.Id);
        Assert.False(stored.IsActive);
    }

    [Fact]
    public async Task Deactivate_MainBranch_ReturnsMainBranchAndKeepsItActive()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        Branch branch = await BranchDatabase.SeedBranchAsync(options, TenantA, "Matriz", true, "OS", "V", "A");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.DeactivateAsync(branch.Id, CancellationToken.None);
        Assert.Equal(BranchCommandStatus.MainBranch, result.Status);
        using TmsDbContext readContext = RoleDatabase.CreateContext(options, TenantA);
        Branch stored = await readContext.Set<Branch>().SingleAsync(candidate => candidate.Id == branch.Id);
        Assert.True(stored.IsActive);
    }

    [Fact]
    public async Task Deactivate_MissingBranch_ReturnsNotFound()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        await BranchDatabase.SeedBranchAsync(options, TenantA, "Matriz", true, "OS", "V", "A");
        using TmsDbContext context = RoleDatabase.CreateContext(options, TenantA);
        BranchManagement branchManagement = new BranchManagement(context, new FixedCurrentTenant(TenantA));
        BranchCommandResult result = await branchManagement.DeactivateAsync(Guid.NewGuid(), CancellationToken.None);
        Assert.Equal(BranchCommandStatus.NotFound, result.Status);
        Assert.Null(result.Branch);
    }
}
