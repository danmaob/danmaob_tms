using System;

namespace DanmaobTms.Api.Identity;

public sealed record AccessTokenResponse(string AccessToken, DateTimeOffset AccessTokenExpiresAt);
