using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class TenantTests
{
    private static readonly Guid AccountId = Guid.Parse("5a6b7c8d-9e0f-4a1b-8c2d-3e4f5a6b7c8d");

    [Fact]
    public void Constructor_ValidData_NormalizesRfcAndLegalName()
    {
        Tenant tenant = new Tenant(AccountId, " tdb010101ab1 ", "  Transportes del Bajio SA de CV  ");

        Assert.Equal(AccountId, tenant.CustomerAccountId);
        Assert.Equal("TDB010101AB1", tenant.Rfc);
        Assert.Equal("Transportes del Bajio SA de CV", tenant.LegalName);
        Assert.True(tenant.IsActive);
        Assert.NotEqual(Guid.Empty, tenant.Id);
    }

    [Fact]
    public void Constructor_PersonRfc_IsAccepted()
    {
        Tenant tenant = new Tenant(AccountId, "PEGJ900101AB1", "Juan Perez Garcia");

        Assert.Equal("PEGJ900101AB1", tenant.Rfc);
    }

    [Fact]
    public void Constructor_EmptyCustomerAccount_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new Tenant(Guid.Empty, "TDB010101AB1", "Transportes del Bajio SA de CV"));

        Assert.Equal("customerAccountId", exception.ParamName);
        Assert.StartsWith("A company requires a customer account.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankRfc_ThrowsArgumentException(string rfc)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new Tenant(AccountId, rfc, "Transportes del Bajio SA de CV"));

        Assert.Equal("rfc", exception.ParamName);
        Assert.StartsWith("A company requires an RFC.", exception.Message);
    }

    [Theory]
    [InlineData("TDB010101AB")]
    [InlineData("TDBX010101AB12")]
    public void Constructor_RfcWithWrongLength_ThrowsArgumentException(string rfc)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new Tenant(AccountId, rfc, "Transportes del Bajio SA de CV"));

        Assert.Equal("rfc", exception.ParamName);
        Assert.StartsWith("An RFC has 12 or 13 characters.", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankLegalName_ThrowsArgumentException(string legalName)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => new Tenant(AccountId, "TDB010101AB1", legalName));

        Assert.Equal("legalName", exception.ParamName);
        Assert.StartsWith("A company requires a legal name.", exception.Message);
    }

    [Fact]
    public void Deactivate_ActiveTenant_BecomesInactive()
    {
        Tenant tenant = new Tenant(AccountId, "TDB010101AB1", "Transportes del Bajio SA de CV");
        tenant.Deactivate();

        Assert.False(tenant.IsActive);
    }
}
