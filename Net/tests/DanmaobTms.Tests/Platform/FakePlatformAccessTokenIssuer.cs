using System;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;

namespace DanmaobTms.Tests.Platform;

public sealed class FakePlatformAccessTokenIssuer : IPlatformAccessTokenIssuer
{
    public const string Token = "platform-access-token";

    public static readonly DateTimeOffset ExpiresAt = new DateTimeOffset(2026, 12, 8, 10, 30, 0, TimeSpan.Zero);

    public Guid? LastPlatformAdminId { get; private set; }

    public IssuedAccessToken Issue(Guid platformAdminId)
    {
        LastPlatformAdminId = platformAdminId;
        return new IssuedAccessToken(Token, ExpiresAt);
    }
}
