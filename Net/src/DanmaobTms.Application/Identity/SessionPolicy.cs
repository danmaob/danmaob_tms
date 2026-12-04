using System;

namespace DanmaobTms.Application.Identity;

public sealed record SessionPolicy(TimeSpan RefreshTokenLifetime, int MaxFailedLoginAttempts, TimeSpan LockoutDuration);
