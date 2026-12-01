using System.IO;
using Microsoft.Extensions.Options;

namespace DanmaobTms.Infrastructure.Localization;

public sealed class MessageLocalizationOptionsValidator : IValidateOptions<MessageLocalizationOptions>
{
    public const string DefaultCultureVariable = "Localization__DefaultCulture";

    public ValidateOptionsResult Validate(string? name, MessageLocalizationOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.DefaultCulture))
        {
            return ValidateOptionsResult.Fail("Missing required configuration: " + DefaultCultureVariable);
        }

        string file = Path.Combine(options.ResolveFolder(), options.DefaultCulture + ".json");
        if (!File.Exists(file))
        {
            return ValidateOptionsResult.Fail("Missing message dictionary for the default culture: " + file);
        }

        return ValidateOptionsResult.Success;
    }
}
