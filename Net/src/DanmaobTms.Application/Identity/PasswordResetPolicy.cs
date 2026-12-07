using System;

namespace DanmaobTms.Application.Identity;

public sealed record PasswordResetPolicy(TimeSpan TokenLifetime, string LinkBaseUrl);
