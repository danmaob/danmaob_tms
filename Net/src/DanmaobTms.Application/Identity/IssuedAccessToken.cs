using System;

namespace DanmaobTms.Application.Identity;

public sealed record IssuedAccessToken(string Token, DateTimeOffset ExpiresAt);
