using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace DanmaobTms.Tests.Api;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:DanmaobTms"] = "Server=localhost;Database=DanmaobTms;", ["FileStorage:RootPath"] = Path.Combine(AppContext.BaseDirectory, "api-file-storage"), ["Email:OutboxPath"] = Path.Combine(AppContext.BaseDirectory, "api-email-outbox") }));
    }
}
