using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DanmaobTms.Tests.Api;

public static class PlatformAuthFakes
{
    public static WebApplicationFactory<Program> CreateFactory(ApiFactory baseFactory, IPlatformSignIn platformSignIn, IPlatformSessionStatus platformSessionStatus, ISessionStatus sessionStatus)
    {
        return baseFactory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => Register(services, platformSignIn, platformSessionStatus, sessionStatus)));
    }

    private static void Register(IServiceCollection services, IPlatformSignIn platformSignIn, IPlatformSessionStatus platformSessionStatus, ISessionStatus sessionStatus)
    {
        services.AddSingleton<IPlatformSignIn>(platformSignIn);
        services.AddSingleton<IPlatformSessionStatus>(platformSessionStatus);
        services.AddSingleton<ISessionStatus>(sessionStatus);
    }
}
