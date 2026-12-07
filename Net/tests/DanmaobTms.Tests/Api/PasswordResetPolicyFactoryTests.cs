using System;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Application.Identity;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PasswordResetPolicyFactoryTests
{
    [Fact]
    public void Create_UsesTheConfiguredLifetimeAndAddress()
    {
        PasswordResetOptions options = new PasswordResetOptions();
        options.LinkBaseUrl = "https://app.example.com/restablecer";
        options.TokenMinutes = 30;
        PasswordResetPolicy policy = PasswordResetPolicyFactory.Create(options);
        Assert.Equal(TimeSpan.FromMinutes(30), policy.TokenLifetime);
        Assert.Equal("https://app.example.com/restablecer", policy.LinkBaseUrl);
    }
}
