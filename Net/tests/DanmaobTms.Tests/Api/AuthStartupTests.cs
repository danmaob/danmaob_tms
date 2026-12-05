using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class AuthStartupTests
{
    [Fact]
    public void MissingSigningKey_StopsStartupNamingTheVariable()
    {
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = baseFactory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Auth:SigningKey"] = string.Empty })));
        Exception? exception = Record.Exception(() => factory.CreateClient());
        Assert.NotNull(exception);
        Assert.Contains("Auth__SigningKey", exception.ToString());
    }

    [Fact]
    public void ZeroLoginPermitLimit_StopsStartupNamingTheVariable()
    {
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = baseFactory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["LoginRateLimit:PermitLimit"] = "0" })));
        Exception? exception = Record.Exception(() => factory.CreateClient());
        Assert.NotNull(exception);
        Assert.Contains("LoginRateLimit__PermitLimit", exception.ToString());
    }
}
