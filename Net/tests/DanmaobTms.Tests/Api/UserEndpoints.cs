using DanmaobTms.Application.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DanmaobTms.Tests.Api;

public static class UserEndpoints
{
    public static WebApplicationFactory<Program> CreateFactory(ApiFactory baseFactory, DbContextOptions<TmsDbContext> options, IPasswordReset passwordReset)
    {
        return baseFactory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => Register(services, options, passwordReset)));
    }

    private static void Register(IServiceCollection services, DbContextOptions<TmsDbContext> options, IPasswordReset passwordReset)
    {
        services.RemoveAll<DbContextOptions<TmsDbContext>>();
        services.AddSingleton<DbContextOptions<TmsDbContext>>(options);
        services.AddSingleton<ISessionStatus>(new FakeSessionStatus(true));
        services.AddSingleton<IPasswordReset>(passwordReset);
    }
}
