using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Tests.Api;

public sealed class FakePasswordReset : IPasswordReset
{
    private readonly PasswordResetStatus _confirmResult;

    public string? RequestedEmail { get; private set; }

    public string? ConfirmedToken { get; private set; }

    public string? ConfirmedPassword { get; private set; }

    public int RequestCount { get; private set; }

    public FakePasswordReset(PasswordResetStatus confirmResult)
    {
        _confirmResult = confirmResult;
    }

    public Task RequestAsync(string email, string? ipAddress, CancellationToken cancellationToken)
    {
        RequestedEmail = email;
        RequestCount = RequestCount + 1;
        return Task.CompletedTask;
    }

    public Task<PasswordResetStatus> ConfirmAsync(string token, string newPassword, string? ipAddress, CancellationToken cancellationToken)
    {
        ConfirmedToken = token;
        ConfirmedPassword = newPassword;
        return Task.FromResult(_confirmResult);
    }
}
