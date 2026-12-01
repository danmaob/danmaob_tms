using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class LocalizedErrorTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public LocalizedErrorTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task UnknownRoute_TitleComesFromDefaultDictionary()
    {
        string file = Path.Combine(AppContext.BaseDirectory, "Localization", "es.json");
        Dictionary<string, string> messages = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file)) ?? new Dictionary<string, string>();
        using HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("en-US");

        using HttpResponseMessage response = await client.GetAsync("/api/v1/does-not-exist");
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument document = JsonDocument.Parse(body);

        Assert.Equal(messages["Errors.NotFound"], document.RootElement.GetProperty("title").GetString());
    }
}
