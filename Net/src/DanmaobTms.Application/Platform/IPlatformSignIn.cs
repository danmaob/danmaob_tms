using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Platform;

public interface IPlatformSignIn
{
    public Task<PlatformSignInResult> SignInAsync(string email, string password, string? ipAddress, CancellationToken cancellationToken);
}
