using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Identity;

public class User : Entity, IAudited
{
    public Guid CustomerAccountId { get; private set; }

    public string Email { get; private set; }

    public string DisplayName { get; private set; }

    public bool IsActive { get; private set; }

    public User(Guid customerAccountId, string email, string displayName)
    {
        if (customerAccountId == Guid.Empty)
        {
            throw new ArgumentException("A user requires a customer account.", nameof(customerAccountId));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("A user requires an email.", nameof(email));
        }

        string normalizedEmail = email.Trim().ToLowerInvariant();

        if (!normalizedEmail.Contains('@'))
        {
            throw new ArgumentException("An email must contain '@'.", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("A user requires a display name.", nameof(displayName));
        }

        CustomerAccountId = customerAccountId;
        Email = normalizedEmail;
        DisplayName = displayName.Trim();
        IsActive = true;
    }

    protected User()
    {
        Email = string.Empty;
        DisplayName = string.Empty;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
