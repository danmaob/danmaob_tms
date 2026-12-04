using System;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace DanmaobTms.Infrastructure.Identity;

public sealed class UserPasswordHasher : IUserPasswordHasher
{
    public const string EmptyPasswordMessage = "A password cannot be empty.";
    public const string EmptyPasswordHashMessage = "A password hash cannot be empty.";
    private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

    public string HashPassword(User user, string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException(EmptyPasswordMessage, nameof(password));
        }

        return _passwordHasher.HashPassword(user, password);
    }

    public PasswordCheck VerifyPassword(User user, string passwordHash, string password)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException(EmptyPasswordHashMessage, nameof(passwordHash));
        }

        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException(EmptyPasswordMessage, nameof(password));
        }

        PasswordVerificationResult result = _passwordHasher.VerifyHashedPassword(user, passwordHash, password);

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
