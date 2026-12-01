using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DanmaobTms.Infrastructure.Localization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;

namespace DanmaobTms.Api.Localization;

public static class RequestCultures
{
    public static void Apply(RequestLocalizationOptions options, MessageLocalizationOptions messages)
    {
        string[] cultures = messages.SupportedCultures.Length == 0 ? new string[] { messages.DefaultCulture } : messages.SupportedCultures;
        options.DefaultRequestCulture = new RequestCulture(CultureInfo.InvariantCulture, new CultureInfo(messages.DefaultCulture));
        options.SupportedCultures = new List<CultureInfo> { CultureInfo.InvariantCulture };
        options.SupportedUICultures = cultures.Select(culture => new CultureInfo(culture)).ToList();
        options.FallBackToParentUICultures = true;
    }
}
