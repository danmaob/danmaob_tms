using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class LocalizationStartupTests
{
    [Fact]
    public void MissingDefaultDictionary_StopsStartupNamingTheFile()
    {
        DirectoryInfo folder = Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "localization-tests", Guid.NewGuid().ToString("N")));
        try
        {
            using ApiFactory baseFactory = new ApiFactory();
            using WebApplicationFactory<Program> factory = baseFactory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Localization:Path"] = folder.FullName })));

            Exception? exception = Record.Exception(() => factory.CreateClient());

            Assert.NotNull(exception);
            Assert.Contains("es.json", exception.ToString());
        }
        finally
        {
            folder.Delete(true);
        }
    }
}
