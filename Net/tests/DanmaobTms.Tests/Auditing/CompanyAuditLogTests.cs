using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Auditing;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Auditing;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Auditing;

public sealed class CompanyAuditLogTests
{
    [Fact]
    public async Task List_ReturnsOnlyTheCompanyEntries_NewestFirst()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        AuditEntry role = await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Created, AuditDatabase.JanuaryTenth);
        AuditEntry branch = await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Branch", AuditOperation.Created, AuditDatabase.JanuaryTwelfth);
        await AuditDatabase.AddEntryAsync(options, AuditDatabase.TenantB, null, "Role", AuditOperation.Created, AuditDatabase.JanuaryEleventh);
        await AuditDatabase.AddEntryAsync(options, null, null, "Tenant", AuditOperation.Created, AuditDatabase.JanuaryEleventh);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyAuditLog auditLog = AuditDatabase.CreateAuditLog(context, membership.TenantId);
        CompanyAuditResult result = await auditLog.ListAsync(new AuditFilter(AuditDatabase.JanuaryFirst, AuditDatabase.JanuaryLast, null, null, null), 1, 100, CancellationToken.None);
        Assert.Equal(AuditQueryStatus.Succeeded, result.Status);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.Equal(2, result.Page.Items.Count);
        Assert.Equal(branch.Id, result.Page.Items[0].Id);
        Assert.Equal(role.Id, result.Page.Items[1].Id);
    }

    [Fact]
    public async Task List_ReturnsTheTimesInTheCompanyTimeZone()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AuditDatabase.ChangeTimeZoneAsync(options, membership.TenantId, "America/Tijuana");
        await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Created, AuditDatabase.JanuaryTenth);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyAuditLog auditLog = AuditDatabase.CreateAuditLog(context, membership.TenantId);
        CompanyAuditResult result = await auditLog.ListAsync(new AuditFilter(AuditDatabase.JanuaryFirst, AuditDatabase.JanuaryLast, null, null, null), 1, 100, CancellationToken.None);
        CompanyAuditRecord record = Assert.Single(result.Page.Items);
        Assert.Equal(AuditDatabase.JanuaryTenth, record.OccurredAt);
        Assert.Equal(TimeSpan.FromHours(-8), record.OccurredAt.Offset);
        Assert.Equal(10, record.OccurredAt.Hour);
    }

    [Fact]
    public async Task List_FiltersByTheLocalDatesOfTheCompany()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Created, new DateTimeOffset(2026, 1, 11, 5, 59, 0, TimeSpan.Zero));
        AuditEntry first = await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Created, new DateTimeOffset(2026, 1, 11, 6, 0, 0, TimeSpan.Zero));
        AuditEntry last = await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Created, new DateTimeOffset(2026, 1, 12, 5, 59, 0, TimeSpan.Zero));
        await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Created, new DateTimeOffset(2026, 1, 12, 6, 0, 0, TimeSpan.Zero));
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyAuditLog auditLog = AuditDatabase.CreateAuditLog(context, membership.TenantId);
        CompanyAuditResult result = await auditLog.ListAsync(new AuditFilter(new DateOnly(2026, 1, 11), new DateOnly(2026, 1, 11), null, null, null), 1, 100, CancellationToken.None);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.Equal(last.Id, result.Page.Items[0].Id);
        Assert.Equal(first.Id, result.Page.Items[1].Id);
    }

    [Fact]
    public async Task List_FiltersByEntityUserAndOperation()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        AuditEntry match = await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Modified, AuditDatabase.JanuaryTenth);
        await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Branch", AuditOperation.Modified, AuditDatabase.JanuaryTenth);
        await AuditDatabase.AddEntryAsync(options, membership.TenantId, AuditDatabase.OtherUserId, "Role", AuditOperation.Modified, AuditDatabase.JanuaryTenth);
        await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Created, AuditDatabase.JanuaryTenth);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyAuditLog auditLog = AuditDatabase.CreateAuditLog(context, membership.TenantId);
        CompanyAuditResult result = await auditLog.ListAsync(new AuditFilter(AuditDatabase.JanuaryFirst, AuditDatabase.JanuaryLast, "Role", membership.UserId, AuditOperation.Modified), 1, 100, CancellationToken.None);
        CompanyAuditRecord record = Assert.Single(result.Page.Items);
        Assert.Equal(match.Id, record.Id);
        Assert.Equal("Modified", record.Operation);
    }

    [Fact]
    public async Task List_SecondPage_ReturnsTheOldestEntryAndTheTotal()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        AuditEntry oldest = await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Created, AuditDatabase.JanuaryTenth);
        await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Modified, AuditDatabase.JanuaryEleventh);
        await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Deleted, AuditDatabase.JanuaryTwelfth);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyAuditLog auditLog = AuditDatabase.CreateAuditLog(context, membership.TenantId);
        CompanyAuditResult result = await auditLog.ListAsync(new AuditFilter(AuditDatabase.JanuaryFirst, AuditDatabase.JanuaryLast, null, null, null), 2, 2, CancellationToken.None);
        Assert.Equal(3, result.Page.TotalCount);
        Assert.Equal(2, result.Page.Page);
        Assert.Equal(2, result.Page.PageSize);
        Assert.Equal(oldest.Id, Assert.Single(result.Page.Items).Id);
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(1, 0)]
    [InlineData(1, 501)]
    public async Task List_InvalidPage_ReturnsInvalidPage(int page, int pageSize)
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyAuditLog auditLog = AuditDatabase.CreateAuditLog(context, membership.TenantId);
        CompanyAuditResult result = await auditLog.ListAsync(new AuditFilter(null, null, null, null, null), page, pageSize, CancellationToken.None);
        Assert.Equal(AuditQueryStatus.InvalidPage, result.Status);
        Assert.Empty(result.Page.Items);
    }

    [Fact]
    public async Task List_ToBeforeFrom_ReturnsInvalidDateRange()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyAuditLog auditLog = AuditDatabase.CreateAuditLog(context, membership.TenantId);
        CompanyAuditResult result = await auditLog.ListAsync(new AuditFilter(AuditDatabase.JanuaryLast, AuditDatabase.JanuaryFirst, null, null, null), 1, 100, CancellationToken.None);
        Assert.Equal(AuditQueryStatus.InvalidDateRange, result.Status);
        Assert.Empty(result.Page.Items);
    }

    [Fact]
    public async Task List_UndefinedOperation_ReturnsInvalidFilter()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyAuditLog auditLog = AuditDatabase.CreateAuditLog(context, membership.TenantId);
        CompanyAuditResult result = await auditLog.ListAsync(new AuditFilter(null, null, null, null, (AuditOperation)99), 1, 100, CancellationToken.None);
        Assert.Equal(AuditQueryStatus.InvalidFilter, result.Status);
        Assert.Empty(result.Page.Items);
    }

    [Fact]
    public async Task Export_ReturnsEveryFilteredEntryNewestFirst()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Created, AuditDatabase.JanuaryTenth);
        await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Modified, AuditDatabase.JanuaryEleventh);
        AuditEntry newest = await AuditDatabase.AddEntryAsync(options, membership.TenantId, membership.UserId, "Role", AuditOperation.Deleted, AuditDatabase.JanuaryTwelfth);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanyAuditLog auditLog = AuditDatabase.CreateAuditLog(context, membership.TenantId);
        CompanyAuditResult result = await auditLog.ExportAsync(new AuditFilter(AuditDatabase.JanuaryFirst, AuditDatabase.JanuaryLast, null, null, null), CancellationToken.None);
        Assert.Equal(AuditQueryStatus.Succeeded, result.Status);
        Assert.Equal(3, result.Page.TotalCount);
        Assert.Equal(3, result.Page.PageSize);
        Assert.Equal(3, result.Page.Items.Count);
        Assert.Equal(newest.Id, result.Page.Items[0].Id);
    }
}
