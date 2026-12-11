namespace DanmaobTms.Application.Roles;

public enum RoleCommandStatus
{
    Succeeded = 1,
    NotFound = 2,
    InvalidName = 3,
    UnknownPermission = 4,
    NameTaken = 5,
    SystemRole = 6,
    InUse = 7
}
