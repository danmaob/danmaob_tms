using System;
using System.Threading.Tasks;
using DanmaobTms.Application.Email;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Tests.Identity;

public static class PasswordResetDatabase

{
    public const string NewPassword = "a brand new password 2026";
    public const string LinkBaseUrl = "https://app.example.com/restablecer";
    public static readonly PasswordResetPolicy Policy = new PasswordResetPolicy(TimeSpan.FromMinutes(30), LinkBaseUrl);

    public static PasswordReset CreateReset(TmsDbContext context, TimeProvider clock, IEmailSender emailSender)
    {
        return new PasswordReset(context, new UserPasswordHasher(), new RandomRefreshTokenSecrets(), SessionDatabase.CreateRenewal(context, clock), emailSender, new KeyStringLocalizer(), Policy, clock);
    }

    public static async Task<string> SeedTokenAsync(DbContextOptions<TmsDbContext> options, Guid userId, DateTimeOffset createdAt, DateTimeOffset expiresAt)
    {
        RefreshTokenSecret secret = new RandomRefreshTokenSecrets().Create();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        context.Set<PasswordResetToken>().Add(new PasswordResetToken(userId, secret.Hash, createdAt, expiresAt));
        await context.SaveChangesAsync();
        return secret.Value;
    }
}
