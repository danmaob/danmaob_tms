using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Auditing;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Auditing;

public sealed class AuditQueryRulesTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(1, 500)]
    [InlineData(3, 100)]
    public void IsValidPage_AcceptedValues_ReturnsTrue(int page, int pageSize)
    {
        bool valid = AuditQueryRules.IsValidPage(page, pageSize);
        Assert.True(valid);
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(-1, 100)]
    [InlineData(1, 0)]
    [InlineData(1, 501)]
    public void IsValidPage_RejectedValues_ReturnsFalse(int page, int pageSize)
    {
        bool valid = AuditQueryRules.IsValidPage(page, pageSize);
        Assert.False(valid);
    }

    [Fact]
    public void IsValidRange_ToBeforeFrom_ReturnsFalse()
    {
        bool valid = AuditQueryRules.IsValidRange(new DateOnly(2026, 1, 31), new DateOnly(2026, 1, 1));
        Assert.False(valid);
    }

    [Fact]
    public void IsValidRange_OpenOrOrderedRange_ReturnsTrue()
    {
        Assert.True(AuditQueryRules.IsValidRange(null, null));
        Assert.True(AuditQueryRules.IsValidRange(new DateOnly(2026, 1, 1), null));
        Assert.True(AuditQueryRules.IsValidRange(null, new DateOnly(2026, 1, 1)));
        Assert.True(AuditQueryRules.IsValidRange(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 1)));
    }

    [Fact]
    public void SkipCount_ThirdPage_SkipsTheTwoPreviousPages()
    {
        int skip = AuditQueryRules.SkipCount(3, 100);
        Assert.Equal(200, skip);
    }

    [Fact]
    public void ToUtcStart_MexicoCity_ReturnsSixInTheMorningUtc()
    {
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City");
        DateTimeOffset start = AuditQueryRules.ToUtcStart(new DateOnly(2026, 1, 11), timeZone);
        Assert.Equal(new DateTimeOffset(2026, 1, 11, 6, 0, 0, TimeSpan.Zero), start);
        Assert.Equal(TimeSpan.Zero, start.Offset);
    }

    [Fact]
    public void ToUtcStart_TijuanaInSummer_ReturnsSevenInTheMorningUtc()
    {
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Tijuana");
        DateTimeOffset start = AuditQueryRules.ToUtcStart(new DateOnly(2026, 7, 15), timeZone);
        Assert.Equal(new DateTimeOffset(2026, 7, 15, 7, 0, 0, TimeSpan.Zero), start);
        Assert.Equal(TimeSpan.Zero, start.Offset);
    }

    [Fact]
    public void ToCompanyTime_MexicoCity_KeepsTheInstantWithTheLocalOffset()
    {
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City");
        DateTimeOffset local = AuditQueryRules.ToCompanyTime(new DateTimeOffset(2026, 1, 10, 18, 0, 0, TimeSpan.Zero), timeZone);
        Assert.Equal(new DateTimeOffset(2026, 1, 10, 18, 0, 0, TimeSpan.Zero), local);
        Assert.Equal(TimeSpan.FromHours(-6), local.Offset);
        Assert.Equal(12, local.Hour);
    }

    [Fact]
    public async Task FindTimeZoneAsync_ReturnsTheTimeZoneOfTheCompany()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await AuditDatabase.ChangeTimeZoneAsync(options, membership.TenantId, "America/Tijuana");
        using TmsDbContext context = RoleDatabase.CreateContext(options, membership.TenantId);
        TimeZoneInfo timeZone = await AuditQueryRules.FindTimeZoneAsync(context, membership.TenantId, CancellationToken.None);
        Assert.Equal("America/Tijuana", timeZone.Id);
    }
}
