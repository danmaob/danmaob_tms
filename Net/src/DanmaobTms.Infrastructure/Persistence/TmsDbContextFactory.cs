using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;

namespace DanmaobTms.Infrastructure.Persistence;

public sealed class TmsDbContextFactory : IDesignTimeDbContextFactory<TmsDbContext>
{
    public const string ConnectionStringVariable = "ConnectionStrings__DanmaobTms";

    public TmsDbContext CreateDbContext(string[] args)
    {
        string? connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException($"Missing required configuration: {ConnectionStringVariable}");
        }

        DbContextOptionsBuilder<TmsDbContext> builder = new DbContextOptionsBuilder<TmsDbContext>()
            .UseSqlServer(connectionString);

        return new TmsDbContext(builder.Options, new UnresolvedCurrentTenant(), new SystemCurrentUser(), TimeProvider.System);
    }
}
