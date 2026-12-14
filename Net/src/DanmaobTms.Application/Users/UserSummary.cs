using System;
using System.Collections.Generic;

namespace DanmaobTms.Application.Users;

public sealed record UserSummary(Guid Id, string Email, string DisplayName, bool IsActive, IReadOnlyList<Guid> RoleIds);
