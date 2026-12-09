using System;
using System.IO;
using System.Threading.Tasks;
using DanmaobTms.Api.Platform;
using DanmaobTms.Application.Platform;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PlatformAdminSetupCommandTests
{
    private static ServiceProvider CreateServices(FakePlatformAdminSetup setup)
    {
        ServiceCollection services = new ServiceCollection();
        services.AddScoped<IPlatformAdminSetup>(provider => setup);
        return services.BuildServiceProvider();
    }

    [Fact]
    public void IsRequested_TheCommandAlone_ReturnsTrue()
    {
        Assert.True(PlatformAdminSetupCommand.IsRequested(new string[] { "create-platform-admin" }));
    }

    [Fact]
    public void IsRequested_OtherArguments_ReturnsFalse()
    {
        Assert.False(PlatformAdminSetupCommand.IsRequested(Array.Empty<string>()));
        Assert.False(PlatformAdminSetupCommand.IsRequested(new string[] { "create-platform-admin", "extra" }));
        Assert.False(PlatformAdminSetupCommand.IsRequested(new string[] { "--urls" }));
    }

    [Fact]
    public async Task Run_Created_ReturnsZeroAndPrintsTheResult()
    {
        FakePlatformAdminSetup setup = new FakePlatformAdminSetup(PlatformAdminSetupStatus.Created);
        using ServiceProvider services = CreateServices(setup);
        using StringReader input = new StringReader("root@example.com\na strong platform password\n");
        using StringWriter output = new StringWriter();
        int exitCode = await PlatformAdminSetupCommand.RunAsync(services, input, output);
        Assert.Equal(0, exitCode);
        Assert.Equal("platform-admin-setup: Created" + Environment.NewLine, output.ToString());
        Assert.Equal("root@example.com", setup.Email);
        Assert.Equal("a strong platform password", setup.Password);
    }

    [Fact]
    public async Task Run_ActiveAdministratorExists_ReturnsOneAndPrintsTheResult()
    {
        FakePlatformAdminSetup setup = new FakePlatformAdminSetup(PlatformAdminSetupStatus.ActiveAdminExists);
        using ServiceProvider services = CreateServices(setup);
        using StringReader input = new StringReader("root@example.com\na strong platform password\n");
        using StringWriter output = new StringWriter();
        int exitCode = await PlatformAdminSetupCommand.RunAsync(services, input, output);
        Assert.Equal(1, exitCode);
        Assert.Equal("platform-admin-setup: ActiveAdminExists" + Environment.NewLine, output.ToString());
    }

    [Fact]
    public async Task Run_EmptyInput_PassesEmptyValues()
    {
        FakePlatformAdminSetup setup = new FakePlatformAdminSetup(PlatformAdminSetupStatus.InvalidEmail);
        using ServiceProvider services = CreateServices(setup);
        using StringReader input = new StringReader(string.Empty);
        using StringWriter output = new StringWriter();
        int exitCode = await PlatformAdminSetupCommand.RunAsync(services, input, output);
        Assert.Equal(1, exitCode);
        Assert.Equal(string.Empty, setup.Email);
        Assert.Equal(string.Empty, setup.Password);
    }
}
