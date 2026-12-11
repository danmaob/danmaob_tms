using System.Collections.Generic;

namespace DanmaobTms.Domain.Companies;

public static class CompanyTimeZones
{
    public const string Default = "America/Mexico_City";

    public static IReadOnlyList<string> All { get; } =
    [
        "America/Mexico_City",
        "America/Cancun",
        "America/Matamoros",
        "America/Chihuahua",
        "America/Ciudad_Juarez",
        "America/Mazatlan",
        "America/Hermosillo",
        "America/Tijuana",
        "America/New_York",
        "America/Chicago",
        "America/Denver",
        "America/Phoenix",
        "America/Los_Angeles",
    ];
}
