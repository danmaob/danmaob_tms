using System.Collections.Generic;

namespace DanmaobTms.Api.Roles;

public sealed record RoleRequest(string? Name, IReadOnlyList<string>? Permissions);
