using System;
using System.Collections.Generic;
using DanmaobTms.Application.Email;
using DanmaobTms.Infrastructure.Email;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class EmailStartupTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public EmailStartupTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void Services_ResolveLocalEmailSender()
    {
        IEmailSender sender = _factory.Services.GetRequiredService<IEmailSender>();

        Assert.IsType<LocalEmailSender>(sender);
    }

    [Fact]
    public void MissingOutboxPath_StopsStartupNamingTheVariable()
    {
        using WebApplicationFactory<Program> factory = _factory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Email:OutboxPath"] = string.Empty })));

        Exception? exception = Record.Exception(() => factory.CreateClient());

        Assert.NotNull(exception);
        Assert.Contains("Email__OutboxPath", exception.ToString());
    }
}
