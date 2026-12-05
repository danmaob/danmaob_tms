using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Tests.Api;

public sealed class FakePasswordSignIn : IPasswordSignIn
{
    private readonly PasswordSignInResult _result;

    public string? Email { get; private set; }

    public string? Password { get; private set; }

    public int CallCount { get; private set; }

    public FakePasswordSignIn(PasswordSignInResult result)
    {
        _result = result;
    }

    public Task<PasswordSignInResult> SignInAsync(string email, string password, string? ipAddress, CancellationToken cancellationToken)
    {
        Email = email;
        Password = password;
        CallCount = CallCount + 1;
        return Task.FromResult(_result);
    }
}
