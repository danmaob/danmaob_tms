using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Companies;

public interface ICompanyManagement
{
    public Task<CompanyProfile?> GetAsync(CancellationToken cancellationToken);

    public Task<CompanyCommandResult> UpdateAsync(string legalName, string taxRegime, string fiscalPostalCode, string timeZoneId, CancellationToken cancellationToken);
}
