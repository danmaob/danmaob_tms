using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DanmaobTms.Domain.Common;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Infrastructure.Tenancy;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class TenantWriteInterceptorTests
{
    private static readonly Guid TenantA = Guid.Parse("d4e5f6a7-b8c9-4d0e-8f1a-2b3c4d5e6f7a");
    private static readonly Guid TenantB = Guid.Parse("e5f6a7b8-c9d0-4e1f-9a2b-3c4d5e6f7a8b");

    [Fact]
    public void SaveChanges_AddOwnTenantEntity_Saves()
    {
        DbContextOptions<TmsDbContext> options = CreateOptions();
        using WriteTmsDbContext context = CreateContext(options, new FixedCurrentTenant(TenantA));
        context.Set<WrittenRecord>().Add(new WrittenRecord(TenantA));
        int saved = context.SaveChanges();

        Assert.Equal(1, saved);
    }

    [Fact]
    public void SaveChanges_AddOtherTenantEntity_ThrowsAndSavesNothing()
    {
        DbContextOptions<TmsDbContext> options = CreateOptions();
        using WriteTmsDbContext contextA = CreateContext(options, new FixedCurrentTenant(TenantA));
        contextA.Set<WrittenRecord>().Add(new WrittenRecord(TenantA));
        contextA.Set<WrittenRecord>().Add(new WrittenRecord(TenantB));

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () => contextA.SaveChanges()
        );
        Assert.Equal(TenantWriteInterceptor.ForeignTenantMessage, exception.Message);

        using WriteTmsDbContext readerA = CreateContext(options, new FixedCurrentTenant(TenantA));
        Assert.Empty(readerA.Set<WrittenRecord>().ToList());

        using WriteTmsDbContext readerB = CreateContext(options, new FixedCurrentTenant(TenantB));
        Assert.Empty(readerB.Set<WrittenRecord>().ToList());
    }

    [Fact]
    public void SaveChanges_ModifyOtherTenantEntity_Throws()
    {
        DbContextOptions<TmsDbContext> options = CreateOptions();
        using WriteTmsDbContext context = CreateContext(options, new FixedCurrentTenant(TenantA));

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () =>
            {
                context.Set<WrittenRecord>().Update(new WrittenRecord(TenantB));
                context.SaveChanges();
            }
        );
        Assert.Equal(TenantWriteInterceptor.ForeignTenantMessage, exception.Message);
    }

    [Fact]
    public void SaveChanges_DeleteOtherTenantEntity_Throws()
    {
        DbContextOptions<TmsDbContext> options = CreateOptions();
        using WriteTmsDbContext context = CreateContext(options, new FixedCurrentTenant(TenantA));

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () =>
            {
                context.Set<WrittenRecord>().Remove(new WrittenRecord(TenantB));
                context.SaveChanges();
            }
        );
        Assert.Equal(TenantWriteInterceptor.ForeignTenantMessage, exception.Message);
    }

    [Fact]
    public async Task SaveChangesAsync_AddOtherTenantEntity_Throws()
    {
        DbContextOptions<TmsDbContext> options = CreateOptions();
        using WriteTmsDbContext context = CreateContext(options, new FixedCurrentTenant(TenantA));

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () =>
            {
                context.Set<WrittenRecord>().Add(new WrittenRecord(TenantB));
                return context.SaveChangesAsync();
            }
        );
        Assert.Equal(TenantWriteInterceptor.ForeignTenantMessage, exception.Message);
    }

    [Fact]
    public void SaveChanges_OnlyPlatformEntities_SavesWithoutActiveTenant()
    {
        DbContextOptions<TmsDbContext> options = CreateOptions();
        using WriteTmsDbContext context = CreateContext(options, new UnresolvedCurrentTenant());
        context.Set<PlatformRecord>().Add(new PlatformRecord());
        int saved = context.SaveChanges();

        Assert.Equal(1, saved);
    }

    [Fact]
    public void SaveChanges_TenantEntityWithoutActiveTenant_Throws()
    {
        DbContextOptions<TmsDbContext> options = CreateOptions();
        using WriteTmsDbContext context = CreateContext(options, new UnresolvedCurrentTenant());

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(
            () =>
            {
                context.Set<WrittenRecord>().Add(new WrittenRecord(TenantA));
                context.SaveChanges();
                return;
            }
        );
        Assert.Equal("No active tenant has been resolved for this request.", exception.Message);
    }

    private static DbContextOptions<TmsDbContext> CreateOptions()
        => new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

    private static WriteTmsDbContext CreateContext(DbContextOptions<TmsDbContext> options, ICurrentTenant currentTenant)
        => new WriteTmsDbContext(options, currentTenant);

    private sealed class WrittenRecord : DanmaobTms.Domain.Common.TenantOwnedEntity
    {
        public WrittenRecord(Guid tenantId) : base(tenantId)
        {
        }

        private WrittenRecord()
        {
        }
    }

    private sealed class PlatformRecord : DanmaobTms.Domain.Common.Entity
    {
        public PlatformRecord()
        {
        }
    }

    private sealed class WriteTmsDbContext : TmsDbContext
    {
        public WriteTmsDbContext(DbContextOptions<TmsDbContext> options, ICurrentTenant currentTenant)
            : base(options, currentTenant)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WrittenRecord>()
                .HasKey(record => record.Id);

            modelBuilder.Entity<WrittenRecord>()
                .Property(record => record.TenantId);

            modelBuilder.Entity<PlatformRecord>()
                .HasKey(record => record.Id);

            base.OnModelCreating(modelBuilder);
        }
    }
}
