using DanmaobTms.Application.Tenancy;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Api;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PersistenceStartupTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public PersistenceStartupTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public void Services_ResolveTmsDbContextWithSqlServer()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        TmsDbContext context = scope.ServiceProvider.GetRequiredService<TmsDbContext>();
        Assert.Equal("Microsoft.EntityFrameworkCore.SqlServer", context.Database.ProviderName);
    }
}
