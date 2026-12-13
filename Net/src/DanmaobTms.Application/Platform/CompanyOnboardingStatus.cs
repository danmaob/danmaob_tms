namespace DanmaobTms.Application.Platform;

public enum CompanyOnboardingStatus
{
    Succeeded = 1,
    InvalidRfc = 2,
    InvalidLegalName = 3,
    InvalidPostalCode = 4,
    InvalidSeries = 5,
    InvalidEmail = 6,
    InvalidAdministratorName = 7,
    RfcTaken = 8,
    EmailTaken = 9
}
