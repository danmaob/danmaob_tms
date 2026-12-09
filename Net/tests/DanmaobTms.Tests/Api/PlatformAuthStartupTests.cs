using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PlatformAuthStartupTests
{
    [Fact]
    public void MissingPlatformAudience_StopsStartupNamingTheVariable()
    {
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = baseFactory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["PlatformAuth:Audience"] = string.Empty })));
        Exception? exception = Record.Exception(() => factory.CreateClient());
        Assert.NotNull(exception);
        Assert.Contains("PlatformAuth__Audience", exception.ToString());
    }

    [Fact]
    public void CompanyAudienceOnThePlatform_StopsStartupNamingBothVariables()
    {
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = baseFactory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["PlatformAuth:Audience"] = "danmaob-tms-web" })));
        Exception? exception = Record.Exception(() => factory.CreateClient());
        Assert.NotNull(exception);
        Assert.Contains("PlatformAuth__Audience must differ from Auth__Audience", exception.ToString());
    }
}
