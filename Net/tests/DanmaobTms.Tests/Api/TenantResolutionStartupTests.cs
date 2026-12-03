using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Api.Tenancy;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Api.Errors;
using Microsoft.AspNetCore.Diagnostics;

namespace DanmaobTms.Tests.Api;

public sealed class TenantResolutionStartupTests : IClassFixture<ApiFactory>
{
    private static readonly Guid TenantA = Guid.Parse("6d7e8f9a-0b1c-4d2e-9f3a-4b5c6d7e8f9a");
    private readonly ApiFactory _factory;

    public TenantResolutionStartupTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void Services_ResolveClaimsCurrentTenant()
    {
        IServiceScope scope = _factory.Services.CreateScope();
        ICurrentTenant currentTenant = scope.ServiceProvider.GetRequiredService<ICurrentTenant>();
        Assert.IsType<ClaimsCurrentTenant>(currentTenant);
    }

    [Fact]
    public void Services_RegisterTenantNotResolvedExceptionHandler()
    {
        Assert.Single(_factory.Services.GetServices<IExceptionHandler>().OfType<TenantNotResolvedExceptionHandler>());
    }

    [Fact]
    public void SaveChanges_CompanyEntityOutsideRequest_ThrowsTenantNotResolvedException()
    {
        IServiceScope scope = _factory.Services.CreateScope();
        TmsDbContext context = scope.ServiceProvider.GetRequiredService<TmsDbContext>();
        Role role = new Role(TenantA, "Trafico", false);
        context.Add(role);
        TenantNotResolvedException exception = Assert.Throws<TenantNotResolvedException>(() => context.SaveChanges());
        Assert.Equal("No active tenant has been resolved for this request.", exception.Message);
    }
}
