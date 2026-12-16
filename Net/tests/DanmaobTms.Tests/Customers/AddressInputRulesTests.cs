using DanmaobTms.Application.Customers;
using DanmaobTms.Infrastructure.Customers;
using Xunit;

namespace DanmaobTms.Tests.Customers;

public sealed class AddressInputRulesTests
{
    [Fact]
    public void Normalize_Address_TrimsAndTurnsEmptyPartsIntoNull()
    {
        AddressInput input = new AddressInput(" Planta Silao ", " 36100 ", " Av. Industrial ", " ", null, "Parque Industrial", "Silao", "Guanajuato");
        AddressInput normalized = AddressInputRules.Normalize(input);
        Assert.Equal("Planta Silao", normalized.Name);
        Assert.Equal("36100", normalized.PostalCode);
        Assert.Equal("Av. Industrial", normalized.Street);
        Assert.Null(normalized.ExteriorNumber);
        Assert.Null(normalized.InteriorNumber);
        Assert.Equal("Guanajuato", normalized.State);
    }

    [Theory]
    [InlineData("Planta Silao", "36100", "Av. Industrial", null)]
    [InlineData("", "36100", null, CustomerCommandStatus.InvalidAddressName)]
    [InlineData("Planta Silao", "361", "Av. Industrial", CustomerCommandStatus.InvalidPostalCode)]
    [InlineData("Planta Silao", "36100", "", CustomerCommandStatus.InvalidAddress)]
    public void Validate_Values_ReturnsTheExpectedStatus(string name, string postalCode, string? street, CustomerCommandStatus? expected)
    {
        AddressInput input = new AddressInput(name, postalCode, street, null, null, null, null, null);
        CustomerCommandStatus? status = AddressInputRules.Validate(input);
        Assert.Equal(expected, status);
    }
}
