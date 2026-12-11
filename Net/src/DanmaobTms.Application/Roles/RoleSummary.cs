using System;
using System.Collections.Generic;

namespace DanmaobTms.Application.Roles;

public sealed record RoleSummary(Guid Id, string Name, bool IsSystem, IReadOnlyList<string> Permissions);
