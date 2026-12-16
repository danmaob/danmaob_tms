using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Documents;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Documents;
using DanmaobTms.Infrastructure.Auditing;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Documents;

public sealed class DocumentExpiryService : IDocumentExpiryService
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;
    private readonly TimeProvider _timeProvider;

    public DocumentExpiryService(TmsDbContext context, ICurrentTenant currentTenant, TimeProvider timeProvider)
    {
        _context = context;
        _currentTenant = currentTenant;
        _timeProvider = timeProvider;
    }

    public async Task<ExpiryPolicySettings> GetPolicyAsync(ExpiringDocumentType documentType, CancellationToken cancellationToken)
    {
        List<ExpiryPolicy> policies = await _context.Set<ExpiryPolicy>().AsNoTracking().ToListAsync(cancellationToken);
        return ToSettings(documentType, policies);
    }

    public async Task<IReadOnlyList<DocumentExpiry>> ListCurrentAsync(CancellationToken cancellationToken)
    {
        DateOnly today = await TodayAsync(cancellationToken);
        List<ExpiryPolicy> policies = await _context.Set<ExpiryPolicy>().AsNoTracking().ToListAsync(cancellationToken);
        List<ExpiringDocument> documents = await _context.Set<ExpiringDocument>().AsNoTracking().Where(document => document.IsCurrent).OrderBy(document => document.ExpiresOn).ThenBy(document => document.Id).ToListAsync(cancellationToken);
        List<DocumentExpiry> expiries = documents.Select(document => ToExpiry(document, today, policies)).ToList();
        return expiries;
    }

    private async Task<DateOnly> TodayAsync(CancellationToken cancellationToken)
    {
        TimeZoneInfo timeZone = await AuditQueryRules.FindTimeZoneAsync(_context, _currentTenant.TenantId, cancellationToken);
        DateTimeOffset now = AuditQueryRules.ToCompanyTime(_timeProvider.GetUtcNow(), timeZone);
        return DateOnly.FromDateTime(now.DateTime);
    }

    private static ExpiryPolicySettings ToSettings(ExpiringDocumentType documentType, List<ExpiryPolicy> policies)
    {
        ExpiryPolicy? policy = policies.SingleOrDefault(candidate => candidate.DocumentType == documentType);
        if (policy is null)
        {
            return new ExpiryPolicySettings(documentType, ExpiringDocumentRules.DefaultExpiringSoonDays, ExpiringDocumentRules.DefaultUrgentDays, DispatchRule.Block);
        }
        return new ExpiryPolicySettings(policy.DocumentType, policy.ExpiringSoonDays, policy.UrgentDays, policy.DispatchRule);
    }

    private static DocumentExpiry ToExpiry(ExpiringDocument document, DateOnly today, List<ExpiryPolicy> policies)
    {
        ExpiryPolicySettings settings = ToSettings(document.DocumentType, policies);
        int daysLeft = ExpiringDocumentRules.DaysLeft(document.ExpiresOn, today);
        DocumentStatus status = ExpiringDocumentRules.StatusOn(document.ExpiresOn, today, settings.ExpiringSoonDays, settings.UrgentDays);
        return new DocumentExpiry(document.Id, document.OwnerKind, document.OwnerId, document.DocumentType, document.Number, document.ExpiresOn, daysLeft, status, settings.DispatchRule);
    }
}
