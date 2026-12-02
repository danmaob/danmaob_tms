using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Common;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class TenantQueryFilterTests
{
    public SampleTmsDbContext GetContext() => CreateContext();

    private static SampleTmsDbContext CreateContext()
    {
        DbContextOptions<TmsDbContext> options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new SampleTmsDbContext(options, new UnresolvedCurrentTenant());
    }

    public sealed class SampleRecord : TenantOwnedEntity
    {
        public SampleRecord(Guid tenantId) : base(tenantId)
        {
        }

        private SampleRecord()
        {
        }
    }

    public sealed class SampleTmsDbContext : TmsDbContext
    {
        public SampleTmsDbContext(DbContextOptions<TmsDbContext> options, ICurrentTenant currentTenant)
            : base(options, currentTenant)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase(Guid.NewGuid().ToString());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SampleRecord>()
                .HasKey(record => record.Id);

            modelBuilder.Entity<SampleRecord>()
                .Property(record => record.TenantId);

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<SampleRecord> SampleRecords => Set<SampleRecord>();
    }

    [Fact]
    public void Model_EveryTenantOwnedEntity_HasTenantFilter()
    {
        using SampleTmsDbContext context = GetContext();

        List<IEntityType> tenantEntityTypes = context.Model.GetEntityTypes()
            .Where(entityType => entityType.BaseType is null)
            .Where(entityType => typeof(ITenantOwned).IsAssignableFrom(entityType.ClrType))
            .ToList();

        Assert.Contains(tenantEntityTypes, entityType => entityType.ClrType == typeof(SampleRecord));

        foreach (IEntityType entityType in tenantEntityTypes)
        {
            Assert.NotNull(entityType.FindDeclaredQueryFilter(TmsDbContext.TenantFilterName));
        }
    }

    [Fact]
    public void Query_WithoutActiveTenant_ThrowsInvalidOperationException()
    {
        using SampleTmsDbContext context = GetContext();

        Assert.Throws<InvalidOperationException>(() => context.Set<SampleRecord>().ToList());
    }
}
