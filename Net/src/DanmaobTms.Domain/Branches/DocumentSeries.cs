using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Branches;

public class DocumentSeries : TenantOwnedEntity, IAudited
{
    public DocumentSeries(Branch branch, DocumentType documentType, string series) : base(branch.TenantId)
    {
        if (Enum.IsDefined(documentType) == false)
        {
            throw new ArgumentException("The document type is not supported.", nameof(documentType));
        }

        if (BranchRules.IsValidSeries(series) == false)
        {
            throw new ArgumentException("A series has 1 to 10 letters or digits.", nameof(series));
        }

        BranchId = branch.Id;
        DocumentType = documentType;
        Series = series;
        NextFolio = 1;
    }

    protected DocumentSeries()
    {
        Series = string.Empty;
    }

    public Guid BranchId { get; private set; }
    public DocumentType DocumentType { get; private set; }
    public string Series { get; private set; }
    [NotAudited]
    public long NextFolio { get; private set; }

    public void ChangeSeries(string series)
    {
        if (BranchRules.IsValidSeries(series) == false)
        {
            throw new ArgumentException("A series has 1 to 10 letters or digits.", nameof(series));
        }

        Series = series;
    }

    public long TakeFolio()
    {
        long folio = NextFolio;
        NextFolio = folio + 1;
        return folio;
    }
}
