using DanmaobTms.Api.Errors;
using DanmaobTms.Application.Customers;
using Microsoft.AspNetCore.Http;

namespace DanmaobTms.Api.Customers;

public static class CustomerErrors
{
    public const string NotFoundCode = "not_found";

    public const string InvalidRfcCode = "invalid_rfc";

    public const string InvalidLegalNameCode = "invalid_legal_name";

    public const string InvalidTaxRegimeCode = "invalid_tax_regime";

    public const string InvalidPostalCodeCode = "invalid_postal_code";

    public const string InvalidCfdiUseCode = "invalid_cfdi_use";

    public const string InvalidForeignDataCode = "invalid_foreign_data";

    public const string InvalidCreditDaysCode = "invalid_credit_days";

    public const string CustomerRfcTakenCode = "customer_rfc_taken";

    public const string InvalidPageCode = "invalid_page";

    public const string InvalidContactNameCode = "invalid_contact_name";

    public const string InvalidEmailCode = "invalid_email";

    public const string InvalidPhoneCode = "invalid_phone";

    public const string InvalidAddressNameCode = "invalid_address_name";

    public const string InvalidAddressCode = "invalid_address";

    public const string InvalidCustomerFilterCode = "invalid_customer_filter";

    public static CustomerError Describe(CustomerCommandStatus status)
    {
        if (status == CustomerCommandStatus.NotFound)
        {
            return new CustomerError(StatusCodes.Status404NotFound, NotFoundCode, ErrorMessageKeys.NotFound);
        }

        if (status == CustomerCommandStatus.InvalidRfc)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidRfcCode, ErrorMessageKeys.InvalidRfc);
        }

        if (status == CustomerCommandStatus.InvalidLegalName)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidLegalNameCode, ErrorMessageKeys.InvalidLegalName);
        }

        if (status == CustomerCommandStatus.InvalidTaxRegime)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidTaxRegimeCode, ErrorMessageKeys.InvalidTaxRegime);
        }

        if (status == CustomerCommandStatus.InvalidPostalCode)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidPostalCodeCode, ErrorMessageKeys.InvalidPostalCode);
        }

        if (status == CustomerCommandStatus.InvalidCfdiUse)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidCfdiUseCode, ErrorMessageKeys.InvalidCfdiUse);
        }

        if (status == CustomerCommandStatus.InvalidForeignData)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidForeignDataCode, ErrorMessageKeys.InvalidForeignData);
        }

        if (status == CustomerCommandStatus.InvalidCreditDays)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidCreditDaysCode, ErrorMessageKeys.InvalidCreditDays);
        }

        if (status == CustomerCommandStatus.RfcTaken)
        {
            return new CustomerError(StatusCodes.Status409Conflict, CustomerRfcTakenCode, ErrorMessageKeys.CustomerRfcTaken);
        }

        if (status == CustomerCommandStatus.InvalidPage)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidPageCode, ErrorMessageKeys.InvalidPage);
        }

        if (status == CustomerCommandStatus.InvalidContactName)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidContactNameCode, ErrorMessageKeys.InvalidContactName);
        }

        if (status == CustomerCommandStatus.InvalidEmail)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidEmailCode, ErrorMessageKeys.InvalidEmail);
        }

        if (status == CustomerCommandStatus.InvalidPhone)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidPhoneCode, ErrorMessageKeys.InvalidPhone);
        }

        if (status == CustomerCommandStatus.InvalidAddressName)
        {
            return new CustomerError(StatusCodes.Status400BadRequest, InvalidAddressNameCode, ErrorMessageKeys.InvalidAddressName);
        }

        return new CustomerError(StatusCodes.Status400BadRequest, InvalidAddressCode, ErrorMessageKeys.InvalidAddress);
    }
}
