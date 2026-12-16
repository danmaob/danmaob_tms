using System.Linq;

namespace DanmaobTms.Domain.Customers;

public static class ContactRules
{
    public const int NameMaxLength = 200;

    public const int EmailMaxLength = 256;

    public const int PhoneMaxLength = 30;

    public static bool IsValidName(string name)
    {
        return name.Length > 0 && name.Length <= NameMaxLength;
    }

    public static bool IsValidEmail(string? email)
    {
        if (email is null)
        {
            return true;
        }

        int atIndex = email.IndexOf('@');

        if (email.Length > EmailMaxLength)
        {
            return false;
        }

        if (atIndex <= 0)
        {
            return false;
        }

        if (atIndex == email.Length - 1)
        {
            return false;
        }

        if (atIndex != email.LastIndexOf('@'))
        {
            return false;
        }

        return email.Any(char.IsWhiteSpace) == false;
    }

    public static bool IsValidPhone(string? phone)
    {
        if (phone is null)
        {
            return true;
        }

        return phone.Length > 0 && phone.Length <= PhoneMaxLength && phone.All(IsPhoneCharacter);
    }

    private static bool IsPhoneCharacter(char character)
    {
        return char.IsAsciiDigit(character) || character == ' ' || character == '+' || character == '-' || character == '(' || character == ')';
    }
}
