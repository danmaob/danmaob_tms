using System;
using System.Collections.Generic;

namespace DanmaobTms.Api.Users;

public sealed record UserCreateRequest(string? Email, string? DisplayName, IReadOnlyList<Guid>? RoleIds);
