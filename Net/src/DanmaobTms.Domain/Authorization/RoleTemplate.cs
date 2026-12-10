using System.Collections.Generic;

namespace DanmaobTms.Domain.Authorization;

public sealed record RoleTemplate(string Name, IReadOnlyList<string> PermissionCodes);
