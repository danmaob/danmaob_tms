using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Auditing;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Auditing;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Auditing;

public sealed class CompanySecurityLogTests
{
    [Fact]
    public async Task List_ReturnsOnlyTheCompanyEvents_NewestFirst()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        SecurityEvent signIn = await AuditDatabase.AddEventAsync(options, membership.TenantId, membership.UserId, SecurityEventType.LoginSucceeded, AuditDatabase.JanuaryTenth);
        SecurityEvent signOut = await AuditDatabase.AddEventAsync(options, membership.TenantId, membership.UserId, SecurityEventType.LoggedOut, AuditDatabase.JanuaryTwelfth);
        await AuditDatabase.AddEventAsync(options, AuditDatabase.TenantB, AuditDatabase.OtherUserId, SecurityEventType.LoginSucceeded, AuditDatabase.JanuaryEleventh);
        await AuditDatabase.AddEventAsync(options, null, null, SecurityEventType.LoginFailed, AuditDatabase.JanuaryEleventh);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanySecurityLog securityLog = AuditDatabase.CreateSecurityLog(context, membership.TenantId);
        SecurityEventResult result = await securityLog.ListAsync(new SecurityEventFilter(AuditDatabase.JanuaryFirst, AuditDatabase.JanuaryLast, null, null), 1, 100, CancellationToken.None);
        Assert.Equal(AuditQueryStatus.Succeeded, result.Status);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.Equal(signOut.Id, result.Page.Items[0].Id);
        Assert.Equal("LoggedOut", result.Page.Items[0].EventType);
        Assert.Equal(signIn.Id, result.Page.Items[1].Id);
    }

    [Fact]
    public async Task List_FiltersByUserAndEventType()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        SecurityEvent match = await AuditDatabase.AddEventAsync(options, membership.TenantId, membership.UserId, SecurityEventType.LoginFailed, AuditDatabase.JanuaryTenth);
        await AuditDatabase.AddEventAsync(options, membership.TenantId, membership.UserId, SecurityEventType.LoginSucceeded, AuditDatabase.JanuaryTenth);
        await AuditDatabase.AddEventAsync(options, membership.TenantId, AuditDatabase.OtherUserId, SecurityEventType.LoginFailed, AuditDatabase.JanuaryTenth);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanySecurityLog securityLog = AuditDatabase.CreateSecurityLog(context, membership.TenantId);
        SecurityEventResult result = await securityLog.ListAsync(new SecurityEventFilter(AuditDatabase.JanuaryFirst, AuditDatabase.JanuaryLast, membership.UserId, SecurityEventType.LoginFailed), 1, 100, CancellationToken.None);
        SecurityEventRecord record = Assert.Single(result.Page.Items);
        Assert.Equal(match.Id, record.Id);
        Assert.Equal("LoginFailed", record.EventType);
        Assert.Equal("10.0.0.1", record.IpAddress);
    }

    [Fact]
    public async Task List_SecondPage_ReturnsTheOldestEventInTheCompanyTime()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        SecurityEvent oldest = await AuditDatabase.AddEventAsync(options, membership.TenantId, membership.UserId, SecurityEventType.LoginSucceeded, AuditDatabase.JanuaryTenth);
        await AuditDatabase.AddEventAsync(options, membership.TenantId, membership.UserId, SecurityEventType.LoggedOut, AuditDatabase.JanuaryEleventh);
        await AuditDatabase.AddEventAsync(options, membership.TenantId, membership.UserId, SecurityEventType.LoginSucceeded, AuditDatabase.JanuaryTwelfth);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanySecurityLog securityLog = AuditDatabase.CreateSecurityLog(context, membership.TenantId);
        SecurityEventResult result = await securityLog.ListAsync(new SecurityEventFilter(AuditDatabase.JanuaryFirst, AuditDatabase.JanuaryLast, null, null), 2, 2, CancellationToken.None);
        SecurityEventRecord record = Assert.Single(result.Page.Items);
        Assert.Equal(3, result.Page.TotalCount);
        Assert.Equal(oldest.Id, record.Id);
        Assert.Equal(TimeSpan.FromHours(-6), record.OccurredAt.Offset);
        Assert.Equal(12, record.OccurredAt.Hour);
    }

    [Fact]
    public async Task List_PageSizeAboveTheLimit_ReturnsInvalidPage()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanySecurityLog securityLog = AuditDatabase.CreateSecurityLog(context, membership.TenantId);
        SecurityEventResult result = await securityLog.ListAsync(new SecurityEventFilter(null, null, null, null), 1, 501, CancellationToken.None);
        Assert.Equal(AuditQueryStatus.InvalidPage, result.Status);
        Assert.Empty(result.Page.Items);
    }

    [Fact]
    public async Task List_ToBeforeFrom_ReturnsInvalidDateRange()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanySecurityLog securityLog = AuditDatabase.CreateSecurityLog(context, membership.TenantId);
        SecurityEventResult result = await securityLog.ListAsync(new SecurityEventFilter(AuditDatabase.JanuaryLast, AuditDatabase.JanuaryFirst, null, null), 1, 100, CancellationToken.None);
        Assert.Equal(AuditQueryStatus.InvalidDateRange, result.Status);
        Assert.Empty(result.Page.Items);
    }

    [Fact]
    public async Task List_UndefinedEventType_ReturnsInvalidFilter()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanySecurityLog securityLog = AuditDatabase.CreateSecurityLog(context, membership.TenantId);
        SecurityEventResult result = await securityLog.ListAsync(new SecurityEventFilter(null, null, null, (SecurityEventType)99), 1, 100, CancellationToken.None);
        Assert.Equal(AuditQueryStatus.InvalidFilter, result.Status);
        Assert.Empty(result.Page.Items);
    }

    [Fact]
    public async Task Export_ReturnsEveryEventOfTheCompany()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AuditDatabase.AddEventAsync(options, membership.TenantId, membership.UserId, SecurityEventType.LoginSucceeded, AuditDatabase.JanuaryTenth);
        SecurityEvent newest = await AuditDatabase.AddEventAsync(options, membership.TenantId, membership.UserId, SecurityEventType.LoggedOut, AuditDatabase.JanuaryTwelfth);
        await AuditDatabase.AddEventAsync(options, AuditDatabase.TenantB, AuditDatabase.OtherUserId, SecurityEventType.LoginSucceeded, AuditDatabase.JanuaryEleventh);
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        CompanySecurityLog securityLog = AuditDatabase.CreateSecurityLog(context, membership.TenantId);
        SecurityEventResult result = await securityLog.ExportAsync(new SecurityEventFilter(AuditDatabase.JanuaryFirst, AuditDatabase.JanuaryLast, null, null), CancellationToken.None);
        Assert.Equal(AuditQueryStatus.Succeeded, result.Status);
        Assert.Equal(2, result.Page.TotalCount);
        Assert.Equal(2, result.Page.Items.Count);
        Assert.Equal(newest.Id, result.Page.Items[0].Id);
    }
}
