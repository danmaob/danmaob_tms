using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Identity;

public interface IPasswordReset
{
    public Task RequestAsync(string email, string? ipAddress, CancellationToken cancellationToken);

    public Task<PasswordResetStatus> ConfirmAsync(string token, string newPassword, string? ipAddress, CancellationToken cancellationToken);
}
