namespace DanmaobTms.Application.Customers;

public enum CustomerCommandStatus
{
    Succeeded = 1,
    NotFound = 2,
    InvalidRfc = 3,
    InvalidLegalName = 4,
    InvalidTaxRegime = 5,
    InvalidPostalCode = 6,
    InvalidCfdiUse = 7,
    InvalidForeignData = 8,
    InvalidCreditDays = 9,
    RfcTaken = 10,
    InvalidPage = 11,
    InvalidContactName = 12,
    InvalidEmail = 13,
    InvalidPhone = 14,
    InvalidAddressName = 15,
    InvalidAddress = 16
}
