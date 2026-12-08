using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class PlatformAdmin : Entity
{
    public string Email { get; private set; }

    public bool IsActive { get; private set; }

    [SensitiveData]
    public string? PasswordHash { get; private set; }

    public int FailedLoginCount { get; private set; }

    public DateTimeOffset? LockoutEndsAt { get; private set; }

    public PlatformAdmin(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("A platform administrator requires an email.", nameof(email));
        }

        string normalizedEmail = email.Trim().ToLowerInvariant();

        if (normalizedEmail.Contains('@') == false)
        {
            throw new ArgumentException("An email must contain '@'.", nameof(email));
        }

        Email = normalizedEmail;

        IsActive = true;
    }

    protected PlatformAdmin()
    {
        Email = string.Empty;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("A password hash cannot be empty.", nameof(passwordHash));
        }

        PasswordHash = passwordHash;

        FailedLoginCount = 0;

        LockoutEndsAt = null;
    }

    public bool IsLockedOut(DateTimeOffset now)
    {
        if (LockoutEndsAt is null)
        {
            return false;
        }

        return now < LockoutEndsAt;
    }

    public void RegisterFailedLogin(DateTimeOffset now, int maxFailedAttempts, TimeSpan lockoutDuration)
    {
        if (maxFailedAttempts < 1)
        {
            throw new ArgumentException("The maximum of failed attempts must be at least 1.", nameof(maxFailedAttempts));
        }

        if (lockoutDuration <= TimeSpan.Zero)
        {
            throw new ArgumentException("A lockout duration must be positive.", nameof(lockoutDuration));
        }

        if (now.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("A login time must be in UTC.", nameof(now));
        }

        FailedLoginCount++;

        if (FailedLoginCount < maxFailedAttempts)
        {
            return;
        }

        LockoutEndsAt = now.Add(lockoutDuration);

        FailedLoginCount = 0;
    }

    public void RegisterSuccessfulLogin()
    {
        FailedLoginCount = 0;

        LockoutEndsAt = null;
    }
}
