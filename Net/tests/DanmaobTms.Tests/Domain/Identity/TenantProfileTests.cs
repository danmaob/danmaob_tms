using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class TenantProfileTests
{
    private static readonly Guid AccountA = Guid.Parse("5e6f7a8b-9c0d-4e1f-8a2b-3c4d5e6f7a8b");

    [Fact]
    public void Constructor_NewCompany_HasMexicoCityAndNoFiscalData()
    {
        Tenant tenant = new Tenant(AccountA, "TRA010101AB1", "Transportes del Bajio");
        Assert.Equal("America/Mexico_City", tenant.TimeZoneId);
        Assert.Null(tenant.TaxRegime);
        Assert.Null(tenant.FiscalPostalCode);
    }

    [Fact]
    public void UpdateFiscalData_ValidData_KeepsTheTrimmedLegalNameAndTheCodes()
    {
        Tenant tenant = new Tenant(AccountA, "TRA010101AB1", "Transportes del Bajio");
        tenant.UpdateFiscalData("  Transportes del Bajio SA de CV  ", "601", "36500");
        Assert.Equal("Transportes del Bajio SA de CV", tenant.LegalName);
        Assert.Equal("601", tenant.TaxRegime);
        Assert.Equal("36500", tenant.FiscalPostalCode);
        Assert.Equal("TRA010101AB1", tenant.Rfc);
    }

    [Fact]
    public void UpdateFiscalData_BlankLegalName_ThrowsArgumentExceptionAndKeepsTheData()
    {
        Tenant tenant = new Tenant(AccountA, "TRA010101AB1", "Transportes del Bajio");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => tenant.UpdateFiscalData("   ", "601", "36500"));
        Assert.Equal("legalName", exception.ParamName);
        Assert.StartsWith("A legal name has 1 to 300 characters.", exception.Message);
        Assert.Equal("Transportes del Bajio", tenant.LegalName);
        Assert.Null(tenant.TaxRegime);
    }

    [Fact]
    public void UpdateFiscalData_InvalidTaxRegime_ThrowsArgumentException()
    {
        Tenant tenant = new Tenant(AccountA, "TRA010101AB1", "Transportes del Bajio");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => tenant.UpdateFiscalData("Transportes del Bajio", "60", "36500"));
        Assert.Equal("taxRegime", exception.ParamName);
        Assert.StartsWith("A tax regime is a code of 3 digits.", exception.Message);
    }

    [Fact]
    public void UpdateFiscalData_InvalidPostalCode_ThrowsArgumentException()
    {
        Tenant tenant = new Tenant(AccountA, "TRA010101AB1", "Transportes del Bajio");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => tenant.UpdateFiscalData("Transportes del Bajio", "601", "3650"));
        Assert.Equal("fiscalPostalCode", exception.ParamName);
        Assert.StartsWith("A postal code has 5 digits.", exception.Message);
    }

    [Fact]
    public void ChangeTimeZone_SupportedZone_ChangesIt()
    {
        Tenant tenant = new Tenant(AccountA, "TRA010101AB1", "Transportes del Bajio");
        tenant.ChangeTimeZone("America/Tijuana");
        Assert.Equal("America/Tijuana", tenant.TimeZoneId);
    }

    [Fact]
    public void ChangeTimeZone_UnsupportedZone_ThrowsArgumentExceptionAndKeepsTheZone()
    {
        Tenant tenant = new Tenant(AccountA, "TRA010101AB1", "Transportes del Bajio");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => tenant.ChangeTimeZone("Europe/Madrid"));
        Assert.Equal("timeZoneId", exception.ParamName);
        Assert.StartsWith("The time zone is not supported.", exception.Message);
        Assert.Equal("America/Mexico_City", tenant.TimeZoneId);
    }
}
