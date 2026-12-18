using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Documents;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Application.Units;
using DanmaobTms.Domain.Documents;
using DanmaobTms.Domain.Units;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Units;

public sealed class UnitDocuments : IUnitDocuments
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;
    private readonly IDocumentExpiryService _documentExpiryService;

    public UnitDocuments(TmsDbContext context, ICurrentTenant currentTenant, IDocumentExpiryService documentExpiryService)
    {
        _context = context;
        _currentTenant = currentTenant;
        _documentExpiryService = documentExpiryService;
    }

    public async Task<UnitDocumentsResult> ListAsync(Guid unitId, CancellationToken cancellationToken)
    {
        bool unitExists = await _context.Set<Unit>().AnyAsync(candidate => candidate.Id == unitId, cancellationToken);

        if (unitExists == false)
        {
            return new UnitDocumentsResult(UnitCommandStatus.NotFound, []);
        }

        IReadOnlyList<DocumentExpiry> documents = await ListCurrentAsync(unitId, cancellationToken);

        return new UnitDocumentsResult(UnitCommandStatus.Succeeded, documents);
    }

    public async Task<UnitDocumentsResult> RegisterAsync(Guid unitId, DocumentInput input, CancellationToken cancellationToken)
    {
        DocumentInput normalized = UnitInputRules.NormalizeDocument(input);

        UnitCommandStatus? failure = UnitInputRules.ValidateDocument(normalized);

        if (failure is not null)
        {
            return new UnitDocumentsResult(failure.Value, []);
        }

        bool unitExists = await _context.Set<Unit>().AnyAsync(candidate => candidate.Id == unitId, cancellationToken);

        if (unitExists == false)
        {
            return new UnitDocumentsResult(UnitCommandStatus.NotFound, []);
        }

        List<ExpiringDocument> previous = await _context.Set<ExpiringDocument>().Where(candidate => candidate.OwnerKind == DocumentOwnerKind.Unit && candidate.OwnerId == unitId && candidate.DocumentType == normalized.DocumentType && candidate.IsCurrent).ToListAsync(cancellationToken);

        previous.ForEach(document => document.MarkReplaced());

        DateOnly expiresOn = normalized.ExpiresOn ?? DateOnly.MinValue;

        ExpiringDocument created = new ExpiringDocument(_currentTenant.TenantId, DocumentOwnerKind.Unit, unitId, normalized.DocumentType, normalized.Number, normalized.Issuer, normalized.IssuedOn, expiresOn);

        _context.Set<ExpiringDocument>().Add(created);

        await _context.SaveChangesAsync(cancellationToken);

        IReadOnlyList<DocumentExpiry> documents = await ListCurrentAsync(unitId, cancellationToken);

        return new UnitDocumentsResult(UnitCommandStatus.Succeeded, documents);
    }

    private async Task<IReadOnlyList<DocumentExpiry>> ListCurrentAsync(Guid unitId, CancellationToken cancellationToken)
    {
        IReadOnlyList<DocumentExpiry> current = await _documentExpiryService.ListCurrentAsync(cancellationToken);

        return current.Where(expiry => expiry.OwnerKind == DocumentOwnerKind.Unit && expiry.OwnerId == unitId).ToList();
    }
}
