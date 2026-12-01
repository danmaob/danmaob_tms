using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class StartupConfigurationTests
{
    [Fact]
    public void MissingConnectionString_StopsStartupNamingTheVariable()
    {
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = baseFactory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:DanmaobTms"] = string.Empty })));

        Exception? exception = Record.Exception(() => factory.CreateClient());

        Assert.NotNull(exception);
        Assert.Contains("ConnectionStrings__DanmaobTms", exception.ToString());
    }
}
