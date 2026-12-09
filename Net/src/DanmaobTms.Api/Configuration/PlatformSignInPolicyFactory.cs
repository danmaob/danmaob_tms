using System;
using DanmaobTms.Application.Platform;

namespace DanmaobTms.Api.Configuration;

public static class PlatformSignInPolicyFactory
{
    public static PlatformSignInPolicy Create(SessionTokenOptions options)
    {
        return new PlatformSignInPolicy(options.MaxFailedLoginAttempts, TimeSpan.FromMinutes(options.LockoutMinutes));
    }
}
