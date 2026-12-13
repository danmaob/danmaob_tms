using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Platform;

public interface ICompanyOnboarding
{
    public Task<CompanyOnboardingResult> CreateAsync(CompanyOnboardingInput input, string? ipAddress, CancellationToken cancellationToken);
}
