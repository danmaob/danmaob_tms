using System;
using System.IO;
using System.Threading.Tasks;
using DanmaobTms.Infrastructure.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace DanmaobTms.Tests.Localization;

public sealed class JsonMessageDictionaryTests : IDisposable
{
    private readonly DirectoryInfo _folder;

    public JsonMessageDictionaryTests()
    {
        _folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "localization-tests", Guid.NewGuid().ToString("N")));
    }

    public void Dispose()
    {
        _folder.Delete(true);
    }

    [Fact]
    public void Constructor_LoadsEachCultureFile()
    {
        WriteDictionary("es", "{\"Greeting\":\"Hola\"}");
        WriteDictionary("en", "{\"Greeting\":\"Hello\"}");

        using JsonMessageDictionary dictionary = CreateDictionary();

        Assert.Equal("Hola", dictionary.GetMessages("es")?["Greeting"]);
        Assert.Equal("Hello", dictionary.GetMessages("en")?["Greeting"]);
        Assert.Null(dictionary.GetMessages("fr"));
    }

    [Fact]
    public void Reload_InvalidJson_KeepsPreviousMessages()
    {
        WriteDictionary("es", "{\"Greeting\":\"Hola\"}");
        using JsonMessageDictionary dictionary = CreateDictionary();
        WriteDictionary("es", "{ not valid json");

        bool reloaded = dictionary.Reload("es");

        Assert.False(reloaded);
        Assert.Equal("Hola", dictionary.GetMessages("es")?["Greeting"]);
    }

    [Fact]
    public async Task EditedFile_IsReloadedWithoutRestart()
    {
        WriteDictionary("es", "{\"Greeting\":\"Hola\"}");
        using JsonMessageDictionary dictionary = CreateDictionary();

        WriteDictionary("es", "{\"Greeting\":\"Buenos dias\"}");
        string? greeting = dictionary.GetMessages("es")?["Greeting"];
        for (int attempt = 0; attempt < 100 && greeting != "Buenos dias"; attempt++)
        {
            await Task.Delay(100);
            greeting = dictionary.GetMessages("es")?["Greeting"];
        }

        Assert.Equal("Buenos dias", greeting);
    }

    private void WriteDictionary(string culture, string json)
    {
        File.WriteAllText(Path.Combine(_folder.FullName, culture + ".json"), json);
    }

    private JsonMessageDictionary CreateDictionary()
    {
        return new JsonMessageDictionary(Options.Create(new MessageLocalizationOptions { Path = _folder.FullName }), NullLogger<JsonMessageDictionary>.Instance);
    }
}
