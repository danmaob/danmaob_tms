using DanmaobTms.Api.Customers;
using DanmaobTms.Application.Customers;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class CustomerErrorsTests
{
    [Theory]
    [InlineData(CustomerCommandStatus.NotFound, 404, "not_found", "Errors.NotFound")]
    [InlineData(CustomerCommandStatus.InvalidRfc, 400, "invalid_rfc", "Errors.InvalidRfc")]
    [InlineData(CustomerCommandStatus.InvalidLegalName, 400, "invalid_legal_name", "Errors.InvalidLegalName")]
    [InlineData(CustomerCommandStatus.InvalidTaxRegime, 400, "invalid_tax_regime", "Errors.InvalidTaxRegime")]
    [InlineData(CustomerCommandStatus.InvalidPostalCode, 400, "invalid_postal_code", "Errors.InvalidPostalCode")]
    [InlineData(CustomerCommandStatus.InvalidCfdiUse, 400, "invalid_cfdi_use", "Errors.InvalidCfdiUse")]
    [InlineData(CustomerCommandStatus.InvalidForeignData, 400, "invalid_foreign_data", "Errors.InvalidForeignData")]
    [InlineData(CustomerCommandStatus.InvalidCreditDays, 400, "invalid_credit_days", "Errors.InvalidCreditDays")]
    [InlineData(CustomerCommandStatus.RfcTaken, 409, "customer_rfc_taken", "Errors.CustomerRfcTaken")]
    [InlineData(CustomerCommandStatus.InvalidPage, 400, "invalid_page", "Errors.InvalidPage")]
    [InlineData(CustomerCommandStatus.InvalidContactName, 400, "invalid_contact_name", "Errors.InvalidContactName")]
    [InlineData(CustomerCommandStatus.InvalidEmail, 400, "invalid_email", "Errors.InvalidEmail")]
    [InlineData(CustomerCommandStatus.InvalidPhone, 400, "invalid_phone", "Errors.InvalidPhone")]
    [InlineData(CustomerCommandStatus.InvalidAddressName, 400, "invalid_address_name", "Errors.InvalidAddressName")]
    [InlineData(CustomerCommandStatus.InvalidAddress, 400, "invalid_address", "Errors.InvalidAddress")]
    public void Describe_Status_ReturnsItsError(CustomerCommandStatus status, int statusCode, string code, string messageKey)
    {
        CustomerError error = CustomerErrors.Describe(status);
        Assert.Equal(statusCode, error.StatusCode);
        Assert.Equal(code, error.Code);
        Assert.Equal(messageKey, error.MessageKey);
    }
}
