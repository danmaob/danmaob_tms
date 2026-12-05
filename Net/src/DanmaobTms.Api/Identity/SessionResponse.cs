using System;

namespace DanmaobTms.Api.Identity;

public sealed record SessionResponse(Guid UserId, Guid TenantId);
