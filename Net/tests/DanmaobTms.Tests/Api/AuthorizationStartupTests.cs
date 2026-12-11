using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Application.Authorization;
using DanmaobTms.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class AuthorizationStartupTests
{
    [Fact]
    public void Services_ResolveUserPermissionsFromTheDatabase()
    {
        using ApiFactory factory = new ApiFactory();
        using IServiceScope scope = factory.Services.CreateScope();
        IUserPermissions userPermissions = scope.ServiceProvider.GetRequiredService<IUserPermissions>();
        Assert.IsType<UserPermissions>(userPermissions);
    }

    [Fact]
    public void Services_IncludeThePermissionHandler()
    {
        using ApiFactory factory = new ApiFactory();
        using IServiceScope scope = factory.Services.CreateScope();
        List<IAuthorizationHandler> handlers = scope.ServiceProvider.GetServices<IAuthorizationHandler>().ToList();
        Assert.Contains(handlers, handler => handler is PermissionAuthorizationHandler);
    }
}
