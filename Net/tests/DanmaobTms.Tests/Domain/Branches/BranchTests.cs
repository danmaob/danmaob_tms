using System;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Common;
using Xunit;

namespace DanmaobTms.Tests.Domain.Branches;

public sealed class BranchTests
{
    private static readonly Guid TenantA = Guid.Parse("6f7a8b9c-0d1e-4f2a-8b3c-4d5e6f7a8b9c");

    [Fact]
    public void Constructor_ValidData_KeepsTheTrimmedNameAndIsActive()
    {
        Branch branch = new Branch(TenantA, "  Matriz  ", true, "36500");
        Assert.Equal(TenantA, branch.TenantId);
        Assert.Equal("Matriz", branch.Name);
        Assert.True(branch.IsMain);
        Assert.Equal("36500", branch.PostalCode);
        Assert.True(branch.IsActive);
        Assert.Null(branch.Street);
    }

    [Fact]
    public void Constructor_BlankName_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Branch(TenantA, "   ", false, "36500"));
        Assert.Equal("name", exception.ParamName);
        Assert.StartsWith("A branch name has 1 to 100 characters.", exception.Message);
    }

    [Fact]
    public void Constructor_InvalidPostalCode_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Branch(TenantA, "Leon", false, "3650"));
        Assert.Equal("postalCode", exception.ParamName);
        Assert.StartsWith("A postal code has 5 digits.", exception.Message);
    }

    [Fact]
    public void UpdateDetails_ValidData_ChangesTheNameAndThePostalCode()
    {
        Branch branch = new Branch(TenantA, "Leon", false, "37000");
        branch.UpdateDetails("  Leon Norte  ", "37500");
        Assert.Equal("Leon Norte", branch.Name);
        Assert.Equal("37500", branch.PostalCode);
    }

    [Fact]
    public void UpdateDetails_InvalidPostalCode_ThrowsArgumentExceptionAndKeepsTheData()
    {
        Branch branch = new Branch(TenantA, "Leon", false, "37000");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => branch.UpdateDetails("Leon Norte", "375"));
        Assert.Equal("postalCode", exception.ParamName);
        Assert.Equal("Leon", branch.Name);
        Assert.Equal("37000", branch.PostalCode);
    }

    [Fact]
    public void UpdateAddress_ValidParts_KeepsThem()
    {
        Branch branch = new Branch(TenantA, "Matriz", true, "36500");
        branch.UpdateAddress("Blvd Diaz Ordaz", "1200", null, "Centro", "Irapuato", "Guanajuato");
        Assert.Equal("Blvd Diaz Ordaz", branch.Street);
        Assert.Equal("1200", branch.ExteriorNumber);
        Assert.Null(branch.InteriorNumber);
        Assert.Equal("Centro", branch.Neighborhood);
        Assert.Equal("Irapuato", branch.Municipality);
        Assert.Equal("Guanajuato", branch.State);
    }

    [Fact]
    public void UpdateAddress_EmptyStreet_ThrowsArgumentException()
    {
        Branch branch = new Branch(TenantA, "Matriz", true, "36500");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => branch.UpdateAddress("", "1200", null, "Centro", "Irapuato", "Guanajuato"));
        Assert.Equal("street", exception.ParamName);
        Assert.StartsWith("An address part is null or has 1 to 100 characters.", exception.Message);
    }

    [Fact]
    public void UpdateAddress_LongExteriorNumber_ThrowsArgumentExceptionAndKeepsTheAddress()
    {
        Branch branch = new Branch(TenantA, "Matriz", true, "36500");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => branch.UpdateAddress("Blvd Diaz Ordaz", new string('9', 31), null, "Centro", "Irapuato", "Guanajuato"));
        Assert.Equal("exteriorNumber", exception.ParamName);
        Assert.StartsWith("A number is null or has 1 to 30 characters.", exception.Message);
        Assert.Null(branch.Street);
    }

    [Fact]
    public void Deactivate_SecondaryBranch_IsInactive()
    {
        Branch branch = new Branch(TenantA, "Leon", false, "37000");
        branch.Deactivate();
        Assert.False(branch.IsActive);
    }

    [Fact]
    public void Deactivate_MainBranch_ThrowsInvalidOperationExceptionAndStaysActive()
    {
        Branch branch = new Branch(TenantA, "Matriz", true, "36500");
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => branch.Deactivate());
        Assert.Equal("The main branch cannot be deactivated.", exception.Message);
        Assert.True(branch.IsActive);
    }

    [Fact]
    public void Branch_IsAuditedAndOwnedByACompany()
    {
        Assert.True(typeof(IAudited).IsAssignableFrom(typeof(Branch)));
        Assert.True(typeof(ITenantOwned).IsAssignableFrom(typeof(Branch)));
    }
}
