using System.Collections.Generic;
using Microsoft.Extensions.Localization;

namespace DanmaobTms.Tests.Identity;

public sealed class KeyStringLocalizer : IStringLocalizer

{
    public LocalizedString this[string name]
    {
        get
        {
            return new LocalizedString(name, name);
        }
    }

    public LocalizedString this[string name, params object?[] arguments]
    {
        get
        {
            return new LocalizedString(name, name + "|" + string.Join("|", arguments));
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
    {
        return new List<LocalizedString>();
    }
}
