namespace DanmaobTms.Application.Platform;

public enum PlatformAdminSetupStatus
{
    Created = 1,
    InvalidEmail = 2,
    InvalidPassword = 3,
    ActiveAdminExists = 4,
    EmailTaken = 5
}
