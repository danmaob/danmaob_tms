using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Platform;

namespace DanmaobTms.Tests.Api;

public sealed class FakePlatformSignIn : IPlatformSignIn
{
    private readonly PlatformSignInResult _result;

    public FakePlatformSignIn(PlatformSignInResult result)
    {
        _result = result;
    }

    public string? Email { get; private set; }

    public string? Password { get; private set; }

    public Task<PlatformSignInResult> SignInAsync(string email, string password, string? ipAddress, CancellationToken cancellationToken)
    {
        Email = email;
        Password = password;
        return Task.FromResult(_result);
    }
}
