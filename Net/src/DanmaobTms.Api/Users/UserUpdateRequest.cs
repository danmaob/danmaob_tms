using System;
using System.Collections.Generic;

namespace DanmaobTms.Api.Users;

public sealed record UserUpdateRequest(string? DisplayName, IReadOnlyList<Guid>? RoleIds);
