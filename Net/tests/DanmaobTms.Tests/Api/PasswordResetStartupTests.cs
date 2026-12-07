using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PasswordResetStartupTests
{
    [Fact]
    public void MissingLinkBaseUrl_StopsStartupNamingTheVariable()
    {
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = baseFactory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["PasswordReset:LinkBaseUrl"] = string.Empty })));
        Exception? exception = Record.Exception(() => factory.CreateClient());
        Assert.NotNull(exception);
        Assert.Contains("PasswordReset__LinkBaseUrl", exception.ToString());
    }

    [Fact]
    public void ZeroTokenMinutes_StopsStartupNamingTheVariable()
    {
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = baseFactory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["PasswordReset:TokenMinutes"] = "0" })));
        Exception? exception = Record.Exception(() => factory.CreateClient());
        Assert.NotNull(exception);
        Assert.Contains("PasswordReset__TokenMinutes", exception.ToString());
    }
}
