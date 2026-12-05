using System;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Application.Identity;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class SessionPolicyFactoryTests
{
    [Fact]
    public void Create_UsesTheConfiguredDurationsAndAttempts()
    {
        SessionTokenOptions options = new SessionTokenOptions();
        options.RefreshTokenDays = 7;
        options.MaxFailedLoginAttempts = 5;
        options.LockoutMinutes = 15;
        SessionPolicy policy = SessionPolicyFactory.Create(options);
        Assert.Equal(TimeSpan.FromDays(7), policy.RefreshTokenLifetime);
        Assert.Equal(5, policy.MaxFailedLoginAttempts);
        Assert.Equal(TimeSpan.FromMinutes(15), policy.LockoutDuration);
    }
}
