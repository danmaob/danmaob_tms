using System.Linq;

namespace DanmaobTms.Domain.Branches;

public static class BranchRules
{
    public const string MainBranchName = "Matriz";

    public const int NameMaxLength = 100;

    public const int AddressMaxLength = 100;

    public const int NumberMaxLength = 30;

    public const int SeriesMaxLength = 10;

    public static bool IsValidName(string name)
    {
        return name.Length > 0 && name.Length <= NameMaxLength;
    }

    public static bool IsValidAddressPart(string? value, int maxLength)
    {
        return value is null || (value.Length > 0 && value.Length <= maxLength);
    }

    public static bool IsValidSeries(string series)
    {
        return series.Length > 0 && series.Length <= SeriesMaxLength && series.All(char.IsAsciiLetterOrDigit);
    }
}
