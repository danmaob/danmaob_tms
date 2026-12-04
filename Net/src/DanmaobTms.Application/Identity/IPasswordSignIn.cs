using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Application.Identity;

public interface IPasswordSignIn
{
    public Task<PasswordSignInResult> SignInAsync(string email, string password, string? ipAddress, CancellationToken cancellationToken);
}
