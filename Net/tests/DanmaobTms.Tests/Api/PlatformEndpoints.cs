using System;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DanmaobTms.Tests.Api;

public static class PlatformEndpoints
{
    public static readonly Guid AdminA = Guid.Parse("5c6d7e8f-9a0b-4c1d-8e2f-3a4b5c6d7e8f");

    public static WebApplicationFactory<Program> CreateFactory(ApiFactory baseFactory, DbContextOptions<TmsDbContext> options, IPasswordReset passwordReset)
    {
        return baseFactory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => Register(services, options, passwordReset)));
    }

    public static string IssueToken(WebApplicationFactory<Program> factory)
    {
        IPlatformAccessTokenIssuer issuer = factory.Services.GetRequiredService<IPlatformAccessTokenIssuer>();
        IssuedAccessToken issued = issuer.Issue(AdminA);
        return issued.Token;
    }

    public static string IssueCompanyToken(WebApplicationFactory<Program> factory)
    {
        IAccessTokenIssuer issuer = factory.Services.GetRequiredService<IAccessTokenIssuer>();
        IssuedAccessToken issued = issuer.Issue(AdminA, Guid.Parse("22222222-2222-2222-2222-222222222222"), Guid.Parse("33333333-3333-3333-3333-333333333333"));
        return issued.Token;
    }

    private static void Register(IServiceCollection services, DbContextOptions<TmsDbContext> options, IPasswordReset passwordReset)
    {
        services.RemoveAll<DbContextOptions<TmsDbContext>>();
        services.AddSingleton<DbContextOptions<TmsDbContext>>(options);
        services.AddSingleton<IPlatformSessionStatus>(new FakePlatformSessionStatus(true));
        services.AddSingleton<IPasswordReset>(passwordReset);
    }
}
