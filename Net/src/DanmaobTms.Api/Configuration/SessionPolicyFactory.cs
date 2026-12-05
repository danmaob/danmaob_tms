using System;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Api.Configuration;

public static class SessionPolicyFactory
{
    public static SessionPolicy Create(SessionTokenOptions options)
    {
        return new SessionPolicy(TimeSpan.FromDays(options.RefreshTokenDays), options.MaxFailedLoginAttempts, TimeSpan.FromMinutes(options.LockoutMinutes));
    }
}
