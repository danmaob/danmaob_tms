using System;
using System.Collections.Generic;
using DanmaobTms.Application.Files;
using DanmaobTms.Infrastructure.Files;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class FileStorageStartupTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public FileStorageStartupTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void Services_ResolveLocalFileStorage()
    {
        IFileStorage storage = _factory.Services.GetRequiredService<IFileStorage>();

        Assert.IsType<LocalFileStorage>(storage);
    }

    [Fact]
    public void MissingRootPath_StopsStartupNamingTheVariable()
    {
        using WebApplicationFactory<Program> factory = _factory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["FileStorage:RootPath"] = string.Empty })));

        Exception? exception = Record.Exception(() => factory.CreateClient());

        Assert.NotNull(exception);
        Assert.Contains("FileStorage__RootPath", exception.ToString());
    }
}
