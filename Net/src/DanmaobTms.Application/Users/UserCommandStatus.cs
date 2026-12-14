namespace DanmaobTms.Application.Users;

public enum UserCommandStatus
{
    Succeeded = 1,
    NotFound = 2,
    InvalidEmail = 3,
    InvalidName = 4,
    UnknownRole = 5,
    EmailTaken = 6,
    SelfDeactivation = 7,
    LastAdministrator = 8,
}
