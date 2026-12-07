using System;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Api.Configuration;

public static class PasswordResetPolicyFactory
{
    public static PasswordResetPolicy Create(PasswordResetOptions options)
    {
        return new PasswordResetPolicy(TimeSpan.FromMinutes(options.TokenMinutes), options.LinkBaseUrl);
    }
}
