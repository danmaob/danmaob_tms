using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Branches;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Branches;

public static class BranchQueries
{
    public static async Task<bool> IsNameTakenAsync(TmsDbContext context, string name, Guid exceptBranchId, CancellationToken cancellationToken)
    {
        return await context.Set<Branch>().AnyAsync(candidate => candidate.IsActive && candidate.Name == name && candidate.Id != exceptBranchId, cancellationToken);
    }

    public static async Task<bool> IsSeriesTakenAsync(TmsDbContext context, BranchInput input, Guid exceptBranchId, CancellationToken cancellationToken)
    {
        return await context.Set<DocumentSeries>().AnyAsync(candidate => candidate.BranchId != exceptBranchId && ((candidate.DocumentType == DocumentType.ServiceOrder && candidate.Series == input.ServiceOrderSeries) || (candidate.DocumentType == DocumentType.Trip && candidate.Series == input.TripSeries) || (candidate.DocumentType == DocumentType.Invoice && candidate.Series == input.InvoiceSeries)), cancellationToken);
    }

    public static BranchSummary ToSummary(Branch branch, IReadOnlyList<DocumentSeries> series)
    {
        return new BranchSummary(branch.Id, branch.Name, branch.IsMain, branch.PostalCode, branch.Street, branch.ExteriorNumber, branch.InteriorNumber, branch.Neighborhood, branch.Municipality, branch.State, FindSeries(series, branch.Id, DocumentType.ServiceOrder), FindSeries(series, branch.Id, DocumentType.Trip), FindSeries(series, branch.Id, DocumentType.Invoice));
    }

    public static string? FindSeries(IReadOnlyList<DocumentSeries> series, Guid branchId, DocumentType documentType)
    {
        return series.Where(candidate => candidate.BranchId == branchId && candidate.DocumentType == documentType).Select(candidate => candidate.Series).SingleOrDefault();
    }
}
