using System.Collections.Generic;

namespace DanmaobTms.Domain.Authorization;

public static class PlatformPermissions
{
    public const string TenantsManage = "Platform.Tenants.Manage";

    public const string AuditRead = "Platform.Audit.Read";

    public static IReadOnlyList<string> All { get; } = [TenantsManage, AuditRead];
}
