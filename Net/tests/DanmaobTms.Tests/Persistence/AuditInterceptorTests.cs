using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Common;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Persistence;

public sealed class AuditInterceptorTests
{
    private static readonly Guid TenantA = Guid.Parse("a7b8c9d0-e1f2-4a3b-8c4d-5e6f7a8b9c0d");
    private static readonly Guid AccountA = Guid.Parse("b8c9d0e1-f2a3-4b4c-9d5e-6f7a8b9c0d1e");
    private static readonly Guid UserA = Guid.Parse("c9d0e1f2-a3b4-4c5d-8e6f-7a8b9c0d1e2f");
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 3, 18, 30, 0, TimeSpan.Zero);

    private static AuditTmsDbContext CreateContext(Guid? userId)
    {
        DbContextOptions<TmsDbContext> options = new DbContextOptionsBuilder<TmsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AuditTmsDbContext(options, new FixedCurrentUser(userId), new FixedTimeProvider(Now));
    }

    [Fact]
    public void SaveChanges_AddedAuditedEntity_WritesCreatedEntry()
    {
        using AuditTmsDbContext context = CreateContext(UserA);
        AuditedRecord record = new AuditedRecord(TenantA, AccountA, "Alpha", "secret-1");
        context.Set<AuditedRecord>().Add(record);
        context.SaveChanges();

        AuditEntry entry = context.Set<AuditEntry>().Single();
        Assert.Equal(TenantA, entry.TenantId);
        Assert.Equal(AccountA, entry.CustomerAccountId);
        Assert.Equal(UserA, entry.UserId);
        Assert.Equal("AuditedRecord", entry.EntityName);
        Assert.Equal(record.Id, entry.EntityId);
        Assert.Equal(AuditOperation.Created, entry.Operation);
        Assert.Equal(Now, entry.OccurredAt);
        Assert.Null(entry.OldValues);

        string? newValues = entry.NewValues;
        Assert.NotNull(newValues);
        using JsonDocument document = JsonDocument.Parse(newValues);
        Assert.Equal(5, document.RootElement.EnumerateObject().Count());
        Assert.Equal(record.Id.ToString(), document.RootElement.GetProperty("Id").GetString());
        Assert.Equal("Alpha", document.RootElement.GetProperty("Name").GetString());
        Assert.Equal("***", document.RootElement.GetProperty("Secret").GetString());
    }

    [Fact]
    public void SaveChanges_ModifiedAuditedEntity_WritesOnlyChangedValues()
    {
        using AuditTmsDbContext context = CreateContext(UserA);
        AuditedRecord record = new AuditedRecord(TenantA, AccountA, "Alpha", "secret-1");
        context.Set<AuditedRecord>().Add(record);
        context.SaveChanges();
        record.Rename("Beta");
        context.SaveChanges();

        AuditEntry entry = context.Set<AuditEntry>().Single(candidate => candidate.Operation == AuditOperation.Modified);
        string? oldValues = entry.OldValues;
        Assert.NotNull(oldValues);
        using JsonDocument oldDocument = JsonDocument.Parse(oldValues);
        JsonProperty oldProperty = Assert.Single(oldDocument.RootElement.EnumerateObject());
        Assert.Equal("Name", oldProperty.Name);
        Assert.Equal("Alpha", oldProperty.Value.GetString());
        string? newValues = entry.NewValues;
        Assert.NotNull(newValues);
        using JsonDocument newDocument = JsonDocument.Parse(newValues);
        JsonProperty newProperty = Assert.Single(newDocument.RootElement.EnumerateObject());
        Assert.Equal("Name", newProperty.Name);
        Assert.Equal("Beta", newProperty.Value.GetString());
    }

    [Fact]
    public void SaveChanges_ModifiedSensitiveProperty_MasksBothValues()
    {
        using AuditTmsDbContext context = CreateContext(UserA);
        AuditedRecord record = new AuditedRecord(TenantA, AccountA, "Alpha", "secret-1");
        context.Set<AuditedRecord>().Add(record);
        context.SaveChanges();
        record.ChangeSecret("secret-2");
        context.SaveChanges();

        AuditEntry entry = context.Set<AuditEntry>().Single(candidate => candidate.Operation == AuditOperation.Modified);
        string? oldValues = entry.OldValues;
        Assert.NotNull(oldValues);
        using JsonDocument oldDocument = JsonDocument.Parse(oldValues);
        Assert.Equal("***", oldDocument.RootElement.GetProperty("Secret").GetString());
        string? newValues = entry.NewValues;
        Assert.NotNull(newValues);
        using JsonDocument newDocument = JsonDocument.Parse(newValues);
        Assert.Equal("***", newDocument.RootElement.GetProperty("Secret").GetString());
    }

    [Fact]
    public void SaveChanges_DeletedAuditedEntity_WritesDeletedEntry()
    {
        using AuditTmsDbContext context = CreateContext(UserA);
        AuditedRecord record = new AuditedRecord(TenantA, AccountA, "Alpha", "secret-1");
        context.Set<AuditedRecord>().Add(record);
        context.SaveChanges();
        context.Set<AuditedRecord>().Remove(record);
        context.SaveChanges();

        AuditEntry entry = context.Set<AuditEntry>().Single(candidate => candidate.Operation == AuditOperation.Deleted);
        Assert.Equal(record.Id, entry.EntityId);
        Assert.Null(entry.NewValues);
        string? oldValues = entry.OldValues;
        Assert.NotNull(oldValues);
        using JsonDocument document = JsonDocument.Parse(oldValues);
        Assert.Equal(5, document.RootElement.EnumerateObject().Count());
        Assert.Equal("Alpha", document.RootElement.GetProperty("Name").GetString());
    }

    [Fact]
    public void SaveChanges_EntityWithoutCompanyOrAccount_WritesEntryWithoutThem()
    {
        using AuditTmsDbContext context = CreateContext(UserA);
        GlobalRecord record = new GlobalRecord("Gamma");
        context.Set<GlobalRecord>().Add(record);
        context.SaveChanges();

        AuditEntry entry = context.Set<AuditEntry>().Single();
        Assert.Equal("GlobalRecord", entry.EntityName);
        Assert.Null(entry.TenantId);
        Assert.Null(entry.CustomerAccountId);
    }

    [Fact]
    public void SaveChanges_WithoutUser_WritesSystemEntry()
    {
        using AuditTmsDbContext context = CreateContext(null);
        context.Set<GlobalRecord>().Add(new GlobalRecord("Gamma"));
        context.SaveChanges();

        AuditEntry entry = context.Set<AuditEntry>().Single();
        Assert.Null(entry.UserId);
    }

    [Fact]
    public void SaveChanges_NotAuditedEntity_WritesNoEntry()
    {
        using AuditTmsDbContext context = CreateContext(UserA);
        context.Set<PlainRecord>().Add(new PlainRecord(TenantA));
        context.SaveChanges();

        Assert.Empty(context.Set<AuditEntry>().ToList());
    }

    [Fact]
    public async Task SaveChangesAsync_AddedAuditedEntity_WritesCreatedEntry()
    {
        using AuditTmsDbContext context = CreateContext(UserA);
        AuditedRecord record = new AuditedRecord(TenantA, AccountA, "Alpha", "secret-1");
        context.Set<AuditedRecord>().Add(record);
        await context.SaveChangesAsync();

        AuditEntry entry = context.Set<AuditEntry>().Single();
        Assert.Equal(record.Id, entry.EntityId);
        Assert.Equal(AuditOperation.Created, entry.Operation);
    }

    private sealed class FixedCurrentUser : ICurrentUser
    {
        public Guid? UserId { get; }

        public FixedCurrentUser(Guid? userId)
        {
            UserId = userId;
        }
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        public override DateTimeOffset GetUtcNow()
        {
            return _utcNow;
        }
    }

    private sealed class AuditedRecord : TenantOwnedEntity, IAudited
    {
        public AuditedRecord(Guid tenantId, Guid customerAccountId, string name, string secret) : base(tenantId)
        {
            CustomerAccountId = customerAccountId;
            Name = name;
            Secret = secret;
        }

        private AuditedRecord()
        {
            Name = string.Empty;
            Secret = string.Empty;
        }

        public Guid CustomerAccountId { get; private set; }
        public string Name { get; private set; }

        [SensitiveData]
        public string Secret { get; private set; }
        public void Rename(string name)
        {
            Name = name;
        }
        public void ChangeSecret(string secret)
        {
            Secret = secret;
        }
    }

    private sealed class GlobalRecord : Entity, IAudited
    {
        public GlobalRecord(string name)
        {
            Name = name;
        }

        private GlobalRecord()
        {
            Name = string.Empty;
        }

        public string Name { get; private set; }
    }

    private sealed class PlainRecord : TenantOwnedEntity
    {
        public PlainRecord(Guid tenantId) : base(tenantId)
        {
        }

        private PlainRecord()
        {
        }
    }

    private sealed class AuditTmsDbContext : TmsDbContext
    {
        public AuditTmsDbContext(DbContextOptions<TmsDbContext> options, ICurrentUser currentUser, TimeProvider timeProvider)
            : base(options, new FixedCurrentTenant(TenantA), currentUser, timeProvider)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AuditedRecord>().HasKey(record => record.Id);
            modelBuilder.Entity<AuditedRecord>().Property(record => record.TenantId);
            modelBuilder.Entity<AuditedRecord>().Property(record => record.CustomerAccountId);
            modelBuilder.Entity<AuditedRecord>().Property(record => record.Name);
            modelBuilder.Entity<AuditedRecord>().Property(record => record.Secret);
            modelBuilder.Entity<GlobalRecord>().HasKey(record => record.Id);
            modelBuilder.Entity<GlobalRecord>().Property(record => record.Name);
            modelBuilder.Entity<PlainRecord>().HasKey(record => record.Id);
            modelBuilder.Entity<PlainRecord>().Property(record => record.TenantId);
            base.OnModelCreating(modelBuilder);
        }
    }
}
