using System;
using System.Threading.Tasks;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Branches;

public static class FolioDatabase
{
    public static async Task<Branch> SeedBranchAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, string name, bool isMain)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        Branch branch = new Branch(tenantId, name, isMain, "36500");
        context.Set<Branch>().Add(branch);
        context.Set<DocumentSeries>().Add(new DocumentSeries(branch, DocumentType.ServiceOrder, "OS"));
        context.Set<DocumentSeries>().Add(new DocumentSeries(branch, DocumentType.Trip, "V"));
        await context.SaveChangesAsync();
        return branch;
    }

    public static async Task DeactivateBranchAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, Guid branchId)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        Branch branch = await context.Set<Branch>().SingleAsync(candidate => candidate.Id == branchId);
        branch.Deactivate();
        await context.SaveChangesAsync();
    }
}
