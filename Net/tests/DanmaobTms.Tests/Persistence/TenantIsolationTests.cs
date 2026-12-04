using System;
using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Domain.Common;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class TenantIsolationTests
{
    private static readonly Guid TenantA = Guid.Parse("a1b2c3d4-e5f6-4a7b-8c9d-0e1f2a3b4c5d");
    private static readonly Guid TenantB = Guid.Parse("b2c3d4e5-f6a7-4b8c-9d0e-1f2a3b4c5d6e");
    private static readonly Guid TenantC = Guid.Parse("c3d4e5f6-a7b8-4c9d-0e1f-2a3b4c5d6e7f");

    [Fact]
    public void Query_EachTenant_SeesOnlyItsOwnRecords()
    {
        DbContextOptions<TmsDbContext> options = CreateOptions();
        SeedTwoTenants(options);

        using IsolationTmsDbContext contextA = CreateContext(options, TenantA);
        List<IsolatedRecord> recordsA = contextA.Set<IsolatedRecord>().ToList();
        using IsolationTmsDbContext contextB = CreateContext(options, TenantB);
        List<IsolatedRecord> recordsB = contextB.Set<IsolatedRecord>().ToList();

        Assert.Equal(2, recordsA.Count);
        Assert.All(recordsA, record =>
        {
            Assert.Equal(TenantA, record.TenantId);
        });
        Assert.Single(recordsB);
        Assert.All(recordsB, record =>
        {
            Assert.Equal(TenantB, record.TenantId);
        });
    }

    [Fact]
    public void Query_TenantWithoutRecords_SeesNoRecords()
    {
        DbContextOptions<TmsDbContext> options = CreateOptions();
        SeedTwoTenants(options);
        using IsolationTmsDbContext context = CreateContext(options, TenantC);
        List<IsolatedRecord> records = context.Set<IsolatedRecord>().ToList();

        Assert.Empty(records);
    }

    private static DbContextOptions<TmsDbContext> CreateOptions()
    {
        return new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
    }

    private static IsolationTmsDbContext CreateContext(DbContextOptions<TmsDbContext> options, Guid tenantId)
    {
        return new IsolationTmsDbContext(options, new FixedCurrentTenant(tenantId));
    }

    private static void SeedTwoTenants(DbContextOptions<TmsDbContext> options)
    {
        using IsolationTmsDbContext contextA = CreateContext(options, TenantA);
        contextA.Set<IsolatedRecord>().Add(new IsolatedRecord(TenantA));
        contextA.Set<IsolatedRecord>().Add(new IsolatedRecord(TenantA));
        contextA.SaveChanges();

        using IsolationTmsDbContext contextB = CreateContext(options, TenantB);
        contextB.Set<IsolatedRecord>().Add(new IsolatedRecord(TenantB));
        contextB.SaveChanges();
    }

    private sealed class IsolatedRecord : TenantOwnedEntity
    {
        public IsolatedRecord(Guid tenantId) : base(tenantId)
        {
        }

        private IsolatedRecord()
        {
        }
    }

    private sealed class IsolationTmsDbContext : TmsDbContext
    {
        public IsolationTmsDbContext(DbContextOptions<TmsDbContext> options, ICurrentTenant currentTenant)
            : base(options, currentTenant, new SystemCurrentUser(), TimeProvider.System)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<IsolatedRecord>().HasKey(record => record.Id);
            modelBuilder.Entity<IsolatedRecord>().Property(record => record.TenantId);
            base.OnModelCreating(modelBuilder);
        }
    }
}
