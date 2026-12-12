using DanmaobTms.Application.Branches;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Companies;

namespace DanmaobTms.Infrastructure.Branches;

public static class BranchInputRules
{
    public static BranchInput Normalize(BranchInput input)
    {
        return new BranchInput(input.Name.Trim(), input.PostalCode.Trim(), Clean(input.Street), Clean(input.ExteriorNumber), Clean(input.InteriorNumber), Clean(input.Neighborhood), Clean(input.Municipality), Clean(input.State), input.ServiceOrderSeries.Trim().ToUpperInvariant(), input.TripSeries.Trim().ToUpperInvariant(), input.InvoiceSeries.Trim().ToUpperInvariant());
    }

    public static string? Clean(string? value)
    {
        if (value is null)
        {
            return null;
        }

        string trimmed = value.Trim();

        if (trimmed.Length == 0)
        {
            return null;
        }

        return trimmed;
    }

    public static BranchCommandStatus? Validate(BranchInput input)
    {
        if (BranchRules.IsValidName(input.Name) == false)
        {
            return BranchCommandStatus.InvalidName;
        }

        if (CompanyRules.IsValidPostalCode(input.PostalCode) == false)
        {
            return BranchCommandStatus.InvalidPostalCode;
        }

        if (BranchRules.IsValidAddressPart(input.Street, BranchRules.AddressMaxLength) == false)
        {
            return BranchCommandStatus.InvalidAddress;
        }

        if (BranchRules.IsValidAddressPart(input.ExteriorNumber, BranchRules.NumberMaxLength) == false)
        {
            return BranchCommandStatus.InvalidAddress;
        }

        if (BranchRules.IsValidAddressPart(input.InteriorNumber, BranchRules.NumberMaxLength) == false)
        {
            return BranchCommandStatus.InvalidAddress;
        }

        if (BranchRules.IsValidAddressPart(input.Neighborhood, BranchRules.AddressMaxLength) == false)
        {
            return BranchCommandStatus.InvalidAddress;
        }

        if (BranchRules.IsValidAddressPart(input.Municipality, BranchRules.AddressMaxLength) == false)
        {
            return BranchCommandStatus.InvalidAddress;
        }

        if (BranchRules.IsValidAddressPart(input.State, BranchRules.AddressMaxLength) == false)
        {
            return BranchCommandStatus.InvalidAddress;
        }

        if (BranchRules.IsValidSeries(input.ServiceOrderSeries) == false)
        {
            return BranchCommandStatus.InvalidSeries;
        }

        if (BranchRules.IsValidSeries(input.TripSeries) == false)
        {
            return BranchCommandStatus.InvalidSeries;
        }

        if (BranchRules.IsValidSeries(input.InvoiceSeries) == false)
        {
            return BranchCommandStatus.InvalidSeries;
        }

        return null;
    }
}
