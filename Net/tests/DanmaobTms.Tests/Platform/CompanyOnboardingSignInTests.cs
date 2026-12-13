using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Email;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using DanmaobTms.Tests.Authorization;
using DanmaobTms.Tests.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class CompanyOnboardingSignInTests
{
    private static readonly Guid AdminA = Guid.Parse("5c6d7e8f-9a0b-4c1d-8e2f-3a4b5c6d7e8f");

    [Fact]
    public async Task CreateAsync_ValidData_LetsTheAdministratorSignInAfterSettingThePassword()
    {
        DbContextOptions<TmsDbContext> options = SessionDatabase.CreateOptions();
        StoppedClock clock = new StoppedClock(SessionDatabase.Now);
        CapturingEmailSender emailSender = new CapturingEmailSender();
        using TmsDbContext context = SessionDatabase.CreateContext(options);
        PasswordReset passwordReset = PasswordResetDatabase.CreateReset(context, clock, emailSender);
        CompanyOnboarding onboarding = new CompanyOnboarding(context, options, new StubCurrentUser(AdminA), passwordReset, clock);
        CompanyOnboardingResult result = await onboarding.CreateAsync(new CompanyOnboardingInput("TLE010101AB1", "Transportes Leon SA de CV", "37000", "OSL", "VL", "FL", "ana@example.com", "Ana Leon"), null, CancellationToken.None);
        EmailMessage message = Assert.Single(emailSender.Messages);
        string token = message.Body.Split("?token=")[1].Split('|')[0];
        PasswordResetStatus confirmed = await passwordReset.ConfirmAsync(token, PasswordResetDatabase.NewPassword, null, CancellationToken.None);
        PasswordSignIn signIn = SessionDatabase.CreateSignIn(context, clock);
        PasswordSignInResult signedIn = await signIn.SignInAsync("ana@example.com", PasswordResetDatabase.NewPassword, null, CancellationToken.None);
        Assert.Equal(CompanyOnboardingStatus.Succeeded, result.Status);
        Assert.Equal("ana@example.com", message.To);
        Assert.Equal(PasswordResetStatus.Succeeded, confirmed);
        Assert.Equal(PasswordSignInStatus.Succeeded, signedIn.Status);
    }
}
