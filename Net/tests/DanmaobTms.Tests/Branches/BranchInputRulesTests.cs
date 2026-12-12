using DanmaobTms.Application.Branches;
using DanmaobTms.Infrastructure.Branches;
using Xunit;

namespace DanmaobTms.Tests.Branches;

public sealed class BranchInputRulesTests
{
    [Fact]
    public void Normalize_PaddedValues_TrimsCleansAndUppercases()
    {
        BranchInput input = new BranchInput("  Leon  ", " 37000 ", "  Blvd Lopez Mateos ", "500", "   ", null, "Leon", "Guanajuato", " os ", "v2", " f ");
        BranchInput normalized = BranchInputRules.Normalize(input);
        Assert.Equal("Leon", normalized.Name);
        Assert.Equal("37000", normalized.PostalCode);
        Assert.Equal("Blvd Lopez Mateos", normalized.Street);
        Assert.Null(normalized.InteriorNumber);
        Assert.Null(normalized.Neighborhood);
        Assert.Equal("OS", normalized.ServiceOrderSeries);
        Assert.Equal("V2", normalized.TripSeries);
        Assert.Equal("F", normalized.InvoiceSeries);
    }

    [Fact]
    public void Clean_BlankOrNull_ReturnsNull()
    {
        Assert.Null(BranchInputRules.Clean("   "));
        Assert.Null(BranchInputRules.Clean(null));
        Assert.Equal("Centro", BranchInputRules.Clean(" Centro "));
    }

    [Fact]
    public void Validate_ValidInput_ReturnsNull()
    {
        BranchInput input = BranchDatabase.CreateInput("Leon", "OSL", "VL", "FL");
        BranchCommandStatus? status = BranchInputRules.Validate(input);
        Assert.Null(status);
    }

    [Fact]
    public void Validate_EmptyName_ReturnsInvalidName()
    {
        BranchInput input = BranchDatabase.CreateInput("", "OSL", "VL", "FL");
        BranchCommandStatus? status = BranchInputRules.Validate(input);
        Assert.Equal(BranchCommandStatus.InvalidName, status);
    }

    [Fact]
    public void Validate_ShortPostalCode_ReturnsInvalidPostalCode()
    {
        BranchInput input = BranchDatabase.CreateInput("Leon", "OSL", "VL", "FL") with { PostalCode = "3700" };
        BranchCommandStatus? status = BranchInputRules.Validate(input);
        Assert.Equal(BranchCommandStatus.InvalidPostalCode, status);
    }

    [Fact]
    public void Validate_LongExteriorNumber_ReturnsInvalidAddress()
    {
        BranchInput input = BranchDatabase.CreateInput("Leon", "OSL", "VL", "FL") with { ExteriorNumber = new string('9', 31) };
        BranchCommandStatus? status = BranchInputRules.Validate(input);
        Assert.Equal(BranchCommandStatus.InvalidAddress, status);
    }

    [Fact]
    public void Validate_SeriesWithAHyphen_ReturnsInvalidSeries()
    {
        BranchInput input = BranchDatabase.CreateInput("Leon", "OSL", "V-L", "FL");
        BranchCommandStatus? status = BranchInputRules.Validate(input);
        Assert.Equal(BranchCommandStatus.InvalidSeries, status);
    }
}
