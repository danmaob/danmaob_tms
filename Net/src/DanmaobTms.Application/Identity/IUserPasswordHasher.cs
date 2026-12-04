using DanmaobTms.Domain.Identity;

namespace DanmaobTms.Application.Identity;

public interface IUserPasswordHasher
{
    public string HashPassword(User user, string password);
    public PasswordCheck VerifyPassword(User user, string passwordHash, string password);
}
