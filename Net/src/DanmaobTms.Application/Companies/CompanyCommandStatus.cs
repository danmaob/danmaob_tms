namespace DanmaobTms.Application.Companies;

public enum CompanyCommandStatus
{
    Succeeded = 1,
    NotFound = 2,
    InvalidLegalName = 3,
    InvalidTaxRegime = 4,
    InvalidPostalCode = 5,
    InvalidTimeZone = 6
}
