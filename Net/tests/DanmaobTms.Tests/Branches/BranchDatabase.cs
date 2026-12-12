using System;
using System.Threading.Tasks;
using DanmaobTms.Application.Branches;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Branches;

public static class BranchDatabase
{
    public static async Task<Branch> SeedBranchAsync(DbContextOptions<TmsDbContext> options, Guid tenantId, string name, bool isMain, string serviceOrderSeries, string tripSeries, string invoiceSeries)
    {
        using TmsDbContext context = RoleDatabase.CreateContext(options, tenantId);
        Branch branch = new Branch(tenantId, name, isMain, "36500");
        context.Set<Branch>().Add(branch);
        context.Set<DocumentSeries>().Add(new DocumentSeries(branch, DocumentType.ServiceOrder, serviceOrderSeries));
        context.Set<DocumentSeries>().Add(new DocumentSeries(branch, DocumentType.Trip, tripSeries));
        context.Set<DocumentSeries>().Add(new DocumentSeries(branch, DocumentType.Invoice, invoiceSeries));
        await context.SaveChangesAsync();
        return branch;
    }

    public static BranchInput CreateInput(string name, string serviceOrderSeries, string tripSeries, string invoiceSeries)
    {
        return new BranchInput(name, "37000", "Blvd Lopez Mateos", "500", null, "Centro", "Leon", "Guanajuato", serviceOrderSeries, tripSeries, invoiceSeries);
    }
}
