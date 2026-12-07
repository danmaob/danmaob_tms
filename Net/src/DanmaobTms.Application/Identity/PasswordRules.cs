namespace DanmaobTms.Application.Identity;

public static class PasswordRules
{
    public const int MinLength = 12;
    public const int MaxLength = 128;

    public static bool IsValid(string password)
    {
        if (password.Length < MinLength)
        {
            return false;
        }

        if (password.Length > MaxLength)
        {
            return false;
        }

        return true;
    }
}
