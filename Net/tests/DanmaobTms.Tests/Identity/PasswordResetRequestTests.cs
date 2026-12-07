using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Email;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class PasswordResetRequestTests
{
    private const string IpAddress = "203.0.113.7";

    [Fact]
    public async Task Request_KnownActiveUser_SendsOneEmailWithTheLink()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        await PasswordResetDatabase.CreateReset(context, clock, sender).RequestAsync(" Ana@Example.com ", IpAddress, CancellationToken.None);
        EmailMessage message = Assert.Single(sender.Messages);
        Assert.Equal(SessionDatabase.Email, message.To);
        Assert.Equal("Email.PasswordResetSubject", message.Subject);
        Assert.StartsWith("Email.PasswordResetBody|https://app.example.com/restablecer?token=", message.Body);
        Assert.EndsWith("|30", message.Body);
    }

    [Fact]
    public async Task Request_KnownActiveUser_StoresOnlyTheHashOfTheToken()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        await PasswordResetDatabase.CreateReset(context, clock, sender).RequestAsync(SessionDatabase.Email, IpAddress, CancellationToken.None);
        EmailMessage message = Assert.Single(sender.Messages);
        string token = message.Body.Split("?token=")[1].Split('|')[0];
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        PasswordResetToken stored = await verify.Set<PasswordResetToken>().SingleAsync();
        Assert.Equal(new RandomRefreshTokenSecrets().ComputeHash(token), stored.TokenHash);
        Assert.NotEqual(token, stored.TokenHash);
        Assert.Equal(membership.UserId, stored.UserId);
        Assert.Equal(SessionDatabase.Now, stored.CreatedAt);
        Assert.Equal(SessionDatabase.Now.AddMinutes(30), stored.ExpiresAt);
        Assert.Null(stored.UsedAt);
    }

    [Fact]
    public async Task Request_KnownActiveUser_RecordsTheRequestEvent()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        await PasswordResetDatabase.CreateReset(context, clock, sender).RequestAsync(SessionDatabase.Email, IpAddress, CancellationToken.None);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        SecurityEvent requested = await verify.Set<SecurityEvent>().SingleAsync(candidate => candidate.EventType == SecurityEventType.PasswordResetRequested);
        Assert.Equal(membership.UserId, requested.UserId);
        Assert.Null(requested.TenantId);
        Assert.Equal(IpAddress, requested.IpAddress);
        Assert.Equal(SessionDatabase.Now, requested.OccurredAt);
    }

    [Fact]
    public async Task Request_UnknownEmail_SendsNothingAndStoresNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        await PasswordResetDatabase.CreateReset(context, clock, sender).RequestAsync("nadie@example.com", IpAddress, CancellationToken.None);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        int tokens = await verify.Set<PasswordResetToken>().CountAsync();
        int events = await verify.Set<SecurityEvent>().CountAsync();
        Assert.Empty(sender.Messages);
        Assert.Equal(0, tokens);
        Assert.Equal(0, events);
    }

    [Fact]
    public async Task Request_InactiveUser_SendsNothingAndStoresNothing()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        await SessionDatabase.DeactivateUserAsync(options, membership.UserId);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        await PasswordResetDatabase.CreateReset(context, clock, sender).RequestAsync(SessionDatabase.Email, IpAddress, CancellationToken.None);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        int tokens = await verify.Set<PasswordResetToken>().CountAsync();
        Assert.Empty(sender.Messages);
        Assert.Equal(0, tokens);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Request_BlankEmail_SendsNothing(string email)
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        await PasswordResetDatabase.CreateReset(context, clock, sender).RequestAsync(email, IpAddress, CancellationToken.None);
        Assert.Empty(sender.Messages);
    }

    [Fact]
    public async Task Request_Twice_LeavesOnlyTheLastTokenUsable()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        CapturingEmailSender sender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        await PasswordResetDatabase.CreateReset(context, clock, sender).RequestAsync(SessionDatabase.Email, IpAddress, CancellationToken.None);
        clock.Advance(TimeSpan.FromMinutes(1));
        await PasswordResetDatabase.CreateReset(context, clock, sender).RequestAsync(SessionDatabase.Email, IpAddress, CancellationToken.None);
        using TmsDbContext verify = SessionDatabase.CreateContext(options);
        List<PasswordResetToken> tokens = await verify.Set<PasswordResetToken>().OrderBy(candidate => candidate.CreatedAt).ToListAsync();
        Assert.Equal(2, sender.Messages.Count);
        Assert.Equal(2, tokens.Count);
        Assert.Equal(SessionDatabase.Now.AddMinutes(1), tokens[0].UsedAt);
        Assert.Null(tokens[1].UsedAt);
    }
}
