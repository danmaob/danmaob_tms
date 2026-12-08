using DanmaobTms.Application.Identity;

namespace DanmaobTms.Application.Platform;

public sealed record PlatformSignInResult(PlatformSignInStatus Status, IssuedAccessToken? AccessToken);
