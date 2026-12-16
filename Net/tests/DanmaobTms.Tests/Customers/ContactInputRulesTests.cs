using DanmaobTms.Application.Customers;
using DanmaobTms.Infrastructure.Customers;
using Xunit;

namespace DanmaobTms.Tests.Customers;

public sealed class ContactInputRulesTests
{
    [Fact]
    public void Normalize_Contact_TrimsAndLowercasesTheEmail()
    {
        ContactInput input = new ContactInput(" Maria Lopez ", " Cobranza@Cliente.MX ", "  ", true);
        ContactInput normalized = ContactInputRules.Normalize(input);
        Assert.Equal("Maria Lopez", normalized.Name);
        Assert.Equal("cobranza@cliente.mx", normalized.Email);
        Assert.Null(normalized.Phone);
        Assert.True(normalized.IsBilling);
    }

    [Theory]
    [InlineData("Maria Lopez", "cobranza@cliente.mx", "462 123 4567", null)]
    [InlineData("", null, null, CustomerCommandStatus.InvalidContactName)]
    [InlineData("Maria Lopez", "cobranza", null, CustomerCommandStatus.InvalidEmail)]
    [InlineData("Maria Lopez", null, "462.123", CustomerCommandStatus.InvalidPhone)]
    public void Validate_Values_ReturnsTheExpectedStatus(string name, string? email, string? phone, CustomerCommandStatus? expected)
    {
        ContactInput input = new ContactInput(name, email, phone, false);
        CustomerCommandStatus? status = ContactInputRules.Validate(input);
        Assert.Equal(expected, status);
    }
}
