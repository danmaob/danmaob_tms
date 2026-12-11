using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Companies;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Companies;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Companies;

public sealed class CompanyManagement : ICompanyManagement
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public CompanyManagement(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<CompanyProfile?> GetAsync(CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.TenantId;
        Tenant? tenant = await _context.Set<Tenant>().AsNoTracking().SingleOrDefaultAsync(candidate => candidate.Id == tenantId && candidate.IsActive, cancellationToken);

        if (tenant is null)
        {
            return null;
        }

        return ToProfile(tenant);
    }

    public async Task<CompanyCommandResult> UpdateAsync(string legalName, string taxRegime, string fiscalPostalCode, string timeZoneId, CancellationToken cancellationToken)
    {
        string trimmedLegalName = legalName.Trim();

        if (CompanyRules.IsValidLegalName(trimmedLegalName) == false)
        {
            return new CompanyCommandResult(CompanyCommandStatus.InvalidLegalName, null);
        }

        if (CompanyRules.IsValidTaxRegime(taxRegime) == false)
        {
            return new CompanyCommandResult(CompanyCommandStatus.InvalidTaxRegime, null);
        }

        if (CompanyRules.IsValidPostalCode(fiscalPostalCode) == false)
        {
            return new CompanyCommandResult(CompanyCommandStatus.InvalidPostalCode, null);
        }

        if (CompanyTimeZones.All.Contains(timeZoneId) == false)
        {
            return new CompanyCommandResult(CompanyCommandStatus.InvalidTimeZone, null);
        }

        Guid tenantId = _currentTenant.TenantId;
        Tenant? tenant = await _context.Set<Tenant>().SingleOrDefaultAsync(candidate => candidate.Id == tenantId && candidate.IsActive, cancellationToken);

        if (tenant is null)
        {
            return new CompanyCommandResult(CompanyCommandStatus.NotFound, null);
        }

        tenant.UpdateFiscalData(trimmedLegalName, taxRegime, fiscalPostalCode);
        tenant.ChangeTimeZone(timeZoneId);
        await _context.SaveChangesAsync(cancellationToken);

        return new CompanyCommandResult(CompanyCommandStatus.Succeeded, ToProfile(tenant));
    }

    private static CompanyProfile ToProfile(Tenant tenant)
    {
        return new CompanyProfile(tenant.Id, tenant.Rfc, tenant.LegalName, tenant.TaxRegime, tenant.FiscalPostalCode, tenant.TimeZoneId);
    }
}
