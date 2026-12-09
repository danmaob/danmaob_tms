using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Platform;

public interface IPlatformAdminSetup
{
    public Task<PlatformAdminSetupStatus> CreateFirstAsync(string email, string password, CancellationToken cancellationToken);
}
