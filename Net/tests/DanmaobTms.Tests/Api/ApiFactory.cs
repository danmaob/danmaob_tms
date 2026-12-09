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
        builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Auth:SigningKey"] = "danmaob-tms-test-signing-key-0123456789", ["Auth:Issuer"] = "danmaob-tms", ["Auth:Audience"] = "danmaob-tms-web", ["Auth:AccessTokenMinutes"] = "15", ["Auth:RefreshTokenDays"] = "7", ["Auth:MaxFailedLoginAttempts"] = "5", ["Auth:LockoutMinutes"] = "15", ["LoginRateLimit:PermitLimit"] = "10", ["LoginRateLimit:WindowSeconds"] = "60" }));
        builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["PasswordReset:LinkBaseUrl"] = "https://app.example.com/restablecer", ["PasswordReset:TokenMinutes"] = "30" }));
        builder.ConfigureAppConfiguration((context, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["PlatformAuth:Audience"] = "danmaob-tms-platform", ["PlatformAuth:AccessTokenMinutes"] = "30" }));
    }
}
