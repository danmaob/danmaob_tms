using System.Net.Http;
using DanmaobTms.Application.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DanmaobTms.Tests.Api;

public static class AuthFakes
{
    public static WebApplicationFactory<Program> CreateFactory(ApiFactory baseFactory, IPasswordSignIn passwordSignIn, ISessionRenewal sessionRenewal, ISessionStatus sessionStatus)
    {
        return baseFactory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => Register(services, passwordSignIn, sessionRenewal, sessionStatus)));
    }

    public static HttpClient CreateClient(WebApplicationFactory<Program> factory)
    {
        WebApplicationFactoryClientOptions options = new WebApplicationFactoryClientOptions();
        options.HandleCookies = false;
        return factory.CreateClient(options);
    }

    private static void Register(IServiceCollection services, IPasswordSignIn passwordSignIn, ISessionRenewal sessionRenewal, ISessionStatus sessionStatus)
    {
        services.AddSingleton<IPasswordSignIn>(passwordSignIn);
        services.AddSingleton<ISessionRenewal>(sessionRenewal);
        services.AddSingleton<ISessionStatus>(sessionStatus);
    }
}
