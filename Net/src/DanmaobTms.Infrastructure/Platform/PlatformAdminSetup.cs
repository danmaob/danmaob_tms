using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Platform;

public sealed class PlatformAdminSetup : IPlatformAdminSetup
{
    private readonly TmsDbContext _context;
    private readonly IPlatformAdminPasswordHasher _passwordHasher;

    public PlatformAdminSetup(TmsDbContext context, IPlatformAdminPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<PlatformAdminSetupStatus> CreateFirstAsync(string email, string password, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return PlatformAdminSetupStatus.InvalidEmail;
        }

        string normalizedEmail = email.Trim().ToLowerInvariant();

        if (normalizedEmail.Contains('@') == false)
        {
            return PlatformAdminSetupStatus.InvalidEmail;
        }

        if (PlatformPasswordRules.IsValid(password) == false)
        {
            return PlatformAdminSetupStatus.InvalidPassword;
        }

        bool activeAdminExists = await _context.Set<PlatformAdmin>().AnyAsync(candidate => candidate.IsActive, cancellationToken);

        if (activeAdminExists)
        {
            return PlatformAdminSetupStatus.ActiveAdminExists;
        }

        bool emailTaken = await _context.Set<PlatformAdmin>().AnyAsync(candidate => candidate.Email == normalizedEmail, cancellationToken);

        if (emailTaken)
        {
            return PlatformAdminSetupStatus.EmailTaken;
        }

        PlatformAdmin admin = new PlatformAdmin(normalizedEmail);
        admin.SetPasswordHash(_passwordHasher.HashPassword(admin, password));
        _context.Set<PlatformAdmin>().Add(admin);
        await _context.SaveChangesAsync(cancellationToken);

        return PlatformAdminSetupStatus.Created;
    }
}
