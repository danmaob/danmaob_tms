using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Platform;

namespace DanmaobTms.Tests.Api;

public sealed class FakePlatformAdminSetup : IPlatformAdminSetup
{
    private readonly PlatformAdminSetupStatus _status;

    public FakePlatformAdminSetup(PlatformAdminSetupStatus status)
    {
        _status = status;
    }

    public string? Email { get; private set; }

    public string? Password { get; private set; }

    public Task<PlatformAdminSetupStatus> CreateFirstAsync(string email, string password, CancellationToken cancellationToken)
    {
        Email = email;
        Password = password;
        return Task.FromResult(_status);
    }
}
