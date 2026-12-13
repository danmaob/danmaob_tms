using System;

namespace DanmaobTms.Application.Platform;

public sealed record CompanyOnboardingResult(CompanyOnboardingStatus Status, Guid TenantId);
