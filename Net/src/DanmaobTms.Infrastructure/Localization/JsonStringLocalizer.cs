using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Infrastructure.Localization;

public sealed class JsonStringLocalizer : IStringLocalizer
{
    private readonly JsonMessageDictionary _dictionary;
    private readonly string _defaultCulture;
    private readonly ILogger<JsonStringLocalizer> _logger;

    public JsonStringLocalizer(JsonMessageDictionary dictionary, IOptions<MessageLocalizationOptions> options, ILogger<JsonStringLocalizer> logger)
    {
        _dictionary = dictionary;
        _defaultCulture = options.Value.DefaultCulture;
        _logger = logger;
    }

    public LocalizedString this[string name]
    {
        get
        {
            string? value = Find(name);
            if (value is null)
            {
                _logger.LogWarning("Missing message key {Key}", name);
                return new LocalizedString(name, name, true);
            }

            return new LocalizedString(name, value, false);
        }
    }

    public LocalizedString this[string name, params object?[] arguments]
    {
        get
        {
            LocalizedString message = this[name];
            return new LocalizedString(name, string.Format(CultureInfo.CurrentCulture, message.Value, arguments), message.ResourceNotFound);
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
    {
        IReadOnlyDictionary<string, string>? messages = _dictionary.GetMessages(CultureInfo.CurrentUICulture.Name) ?? _dictionary.GetMessages(_defaultCulture);
        if (messages is null)
        {
            return new List<LocalizedString>();
        }

        return messages.Select(pair => new LocalizedString(pair.Key, pair.Value, false)).ToList();
    }

    private string? Find(string name)
    {
        CultureInfo culture = CultureInfo.CurrentUICulture;
        foreach (string cultureName in new string[] { culture.Name, culture.Parent.Name, _defaultCulture })
        {
            IReadOnlyDictionary<string, string>? messages = _dictionary.GetMessages(cultureName);
            if (messages is not null && messages.TryGetValue(name, out string? value))
            {
                return value;
            }
        }

        return null;
    }
}
