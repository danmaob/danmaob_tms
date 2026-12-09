namespace DanmaobTms.Application.Platform;

public static class PlatformPasswordRules
{
    public const int MinLength = 16;

    public const int MaxLength = 128;

    public static bool IsValid(string password)
    {
        return password.Length >= MinLength && password.Length <= MaxLength;
    }
}
