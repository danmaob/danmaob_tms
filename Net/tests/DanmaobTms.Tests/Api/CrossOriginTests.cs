using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class CrossOriginTests : IClassFixture<ApiFactory>
{
    private const string AllowedOrigin = "https://app.example.com";

    private const string OtherOrigin = "https://other.example.com";

    private readonly ApiFactory _factory;

    public CrossOriginTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AllowedOrigin_ReceivesAllowOriginAndCredentials()
    {
        using WebApplicationFactory<Program> factory = CreateFactory(AllowedOrigin);
        using HttpClient client = factory.CreateClient();
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/health");
        request.Headers.Add("Origin", AllowedOrigin);

        using HttpResponseMessage response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(AllowedOrigin, Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
        Assert.Equal("true", Assert.Single(response.Headers.GetValues("Access-Control-Allow-Credentials")));
    }

    [Fact]
    public async Task OtherOrigin_ReceivesNoAllowOrigin()
    {
        using WebApplicationFactory<Program> factory = CreateFactory(AllowedOrigin);
        using HttpClient client = factory.CreateClient();
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/health");
        request.Headers.Add("Origin", OtherOrigin);

        using HttpResponseMessage response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Preflight_AllowedOrigin_ReturnsNoContentWithAllowOrigin()
    {
        using WebApplicationFactory<Program> factory = CreateFactory(AllowedOrigin);
        using HttpClient client = factory.CreateClient();
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Options, "/api/v1/health");
        request.Headers.Add("Origin", AllowedOrigin);
        request.Headers.Add("Access-Control-Request-Method", "POST");

        using HttpResponseMessage response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(AllowedOrigin, Assert.Single(response.Headers.GetValues("Access-Control-Allow-Origin")));
    }

    [Fact]
    public async Task Preflight_OtherOrigin_ReceivesNoAllowOrigin()
    {
        using WebApplicationFactory<Program> factory = CreateFactory(AllowedOrigin);
        using HttpClient client = factory.CreateClient();
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Options, "/api/v1/health");
        request.Headers.Add("Origin", OtherOrigin);
        request.Headers.Add("Access-Control-Request-Method", "POST");

        using HttpResponseMessage response = await client.SendAsync(request);

        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public void InvalidOrigin_StopsStartupNamingTheVariable()
    {
        using WebApplicationFactory<Program> factory = CreateFactory("*");

        Exception? exception = Record.Exception(() => factory.CreateClient());

        Assert.NotNull(exception);
        Assert.Contains("Cors__AllowedOrigins__0", exception.ToString());
    }

    private WebApplicationFactory<Program> CreateFactory(string allowedOrigin)
    {
        return _factory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Cors:AllowedOrigins:0"] = allowedOrigin })));
    }
}
