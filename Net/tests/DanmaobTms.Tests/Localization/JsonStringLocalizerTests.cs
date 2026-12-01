using System;
using System.Globalization;
using System.IO;
using DanmaobTms.Infrastructure.Localization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Localization;

public sealed class JsonStringLocalizerTests : IDisposable
{
    private readonly DirectoryInfo _folder;
    private readonly JsonMessageDictionary _dictionary;
    private readonly JsonStringLocalizer _localizer;

    public JsonStringLocalizerTests()
    {
        _folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "localization-tests", Guid.NewGuid().ToString("N")));
        File.WriteAllText(Path.Combine(_folder.FullName, "es.json"), "{\"Greeting\":\"Hola\"}");
        IOptions<MessageLocalizationOptions> options = Options.Create(new MessageLocalizationOptions { Path = _folder.FullName });
        _dictionary = new JsonMessageDictionary(options, NullLogger<JsonMessageDictionary>.Instance);
        _localizer = new JsonStringLocalizer(_dictionary, options, NullLogger<JsonStringLocalizer>.Instance);
    }

    public void Dispose()
    {
        _dictionary.Dispose();
        _folder.Delete(true);
    }

    [Fact]
    public void MissingKey_ReturnsKeyWithoutThrowing()
    {
        LocalizedString message = _localizer["Missing.Key"];

        Assert.Equal("Missing.Key", message.Value);
        Assert.True(message.ResourceNotFound);
    }

    [Fact]
    public void UnsupportedCulture_FallsBackToDefaultCulture()
    {
        CultureInfo original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("en-US");

            LocalizedString message = _localizer["Greeting"];

            Assert.Equal("Hola", message.Value);
            Assert.False(message.ResourceNotFound);
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }
}
