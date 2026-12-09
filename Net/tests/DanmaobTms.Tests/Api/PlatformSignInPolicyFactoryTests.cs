using System;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Application.Platform;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PlatformSignInPolicyFactoryTests
{
    [Fact]
    public void Create_UsesTheLockoutOfTheCompanies()
    {
        SessionTokenOptions options = new SessionTokenOptions();
        options.MaxFailedLoginAttempts = 5;
        options.LockoutMinutes = 15;
        PlatformSignInPolicy policy = PlatformSignInPolicyFactory.Create(options);
        Assert.Equal(5, policy.MaxFailedLoginAttempts);
        Assert.Equal(TimeSpan.FromMinutes(15), policy.LockoutDuration);
    }
}
