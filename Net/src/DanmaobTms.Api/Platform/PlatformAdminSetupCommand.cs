using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Platform;
using Microsoft.Extensions.DependencyInjection;

namespace DanmaobTms.Api.Platform;

public static class PlatformAdminSetupCommand
{
    public const string CommandName = "create-platform-admin";

    public const string ResultPrefix = "platform-admin-setup: ";

    public static bool IsRequested(string[] args)
    {
        return args.Length == 1 && args[0] == CommandName;
    }

    public static async Task<int> RunAsync(IServiceProvider services, TextReader input, TextWriter output)
    {
        string email = await input.ReadLineAsync() ?? string.Empty;
        string password = await input.ReadLineAsync() ?? string.Empty;
        using IServiceScope scope = services.CreateScope();
        IPlatformAdminSetup setup = scope.ServiceProvider.GetRequiredService<IPlatformAdminSetup>();
        PlatformAdminSetupStatus status = await setup.CreateFirstAsync(email, password, CancellationToken.None);
        await output.WriteLineAsync(ResultPrefix + status.ToString());

        if (status == PlatformAdminSetupStatus.Created)
        {
            return 0;
        }

        return 1;
    }
}
