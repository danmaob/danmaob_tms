namespace DanmaobTms.Application.Roles;

public sealed record RoleCommandResult(RoleCommandStatus Status, RoleSummary? Role);
