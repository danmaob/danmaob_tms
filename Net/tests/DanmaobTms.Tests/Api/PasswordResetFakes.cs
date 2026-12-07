using DanmaobTms.Application.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace DanmaobTms.Tests.Api;

public static class PasswordResetFakes
{
    public static WebApplicationFactory<Program> CreateFactory(ApiFactory baseFactory, IPasswordReset passwordReset)
    {
        return baseFactory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton<IPasswordReset>(passwordReset)));
    }
}
