using System;

namespace DanmaobTms.Application.Platform;

public sealed record PlatformSignInPolicy(int MaxFailedLoginAttempts, TimeSpan LockoutDuration);
