using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;

namespace DanmaobTms.Application.Platform;

public interface IPlatformAdminPasswordHasher
{
    public string HashPassword(PlatformAdmin admin, string password);

    public PasswordCheck VerifyPassword(PlatformAdmin admin, string passwordHash, string password);
}
