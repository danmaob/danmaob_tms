using System;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace DanmaobTms.Infrastructure.Platform;

public sealed class PlatformAdminPasswordHasher : IPlatformAdminPasswordHasher
{
    public const string EmptyPasswordMessage = "A password cannot be empty.";
    public const string EmptyPasswordHashMessage = "A password hash cannot be empty.";
    private readonly PasswordHasher<PlatformAdmin> _passwordHasher = new PasswordHasher<PlatformAdmin>();

    public string HashPassword(PlatformAdmin admin, string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException(EmptyPasswordMessage, nameof(password));
        }

        return _passwordHasher.HashPassword(admin, password);
    }

    public PasswordCheck VerifyPassword(PlatformAdmin admin, string passwordHash, string password)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException(EmptyPasswordHashMessage, nameof(passwordHash));
        }

        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException(EmptyPasswordMessage, nameof(password));
        }

        PasswordVerificationResult result = _passwordHasher.VerifyHashedPassword(admin, passwordHash, password);

        if (result == PasswordVerificationResult.Success)
        {
            return PasswordCheck.Succeeded;
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            return PasswordCheck.SucceededRehashNeeded;
        }

        return PasswordCheck.Failed;
    }
}
