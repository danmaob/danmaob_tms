using System;
using DanmaobTms.Domain.Documents;
using Xunit;

namespace DanmaobTms.Tests.Domain.Documents;

public sealed class ExpiringDocumentRulesTests
{
    [Fact]
    public void IsValidNumber_Lengths_AcceptOneToFifty()
    {
        Assert.False(ExpiringDocumentRules.IsValidNumber(""));
        Assert.True(ExpiringDocumentRules.IsValidNumber("A"));
        Assert.True(ExpiringDocumentRules.IsValidNumber(new string('X', 50)));
        Assert.False(ExpiringDocumentRules.IsValidNumber(new string('X', 51)));
    }

    [Fact]
    public void IsValidIssuer_NullOrOneToHundred_ReturnsTrue()
    {
        Assert.True(ExpiringDocumentRules.IsValidIssuer(null));
        Assert.False(ExpiringDocumentRules.IsValidIssuer(""));
        Assert.True(ExpiringDocumentRules.IsValidIssuer(new string('X', 100)));
        Assert.False(ExpiringDocumentRules.IsValidIssuer(new string('X', 101)));
    }

    [Theory]
    [InlineData(30, 7)]
    [InlineData(7, 7)]
    [InlineData(0, 0)]
    [InlineData(365, 0)]
    public void IsValidThresholds_AcceptedValues_ReturnsTrue(int expiringSoonDays, int urgentDays)
    {
        bool valid = ExpiringDocumentRules.IsValidThresholds(expiringSoonDays, urgentDays);
        Assert.True(valid);
    }

    [Theory]
    [InlineData(30, -1)]
    [InlineData(7, 30)]
    [InlineData(366, 7)]
    public void IsValidThresholds_RejectedValues_ReturnsFalse(int expiringSoonDays, int urgentDays)
    {
        bool valid = ExpiringDocumentRules.IsValidThresholds(expiringSoonDays, urgentDays);
        Assert.False(valid);
    }

    [Theory]
    [InlineData(ExpiringDocumentType.FederalLicense, DocumentOwnerKind.Operator, true)]
    [InlineData(ExpiringDocumentType.FederalLicense, DocumentOwnerKind.Unit, false)]
    [InlineData(ExpiringDocumentType.SctPermit, DocumentOwnerKind.Unit, true)]
    [InlineData(ExpiringDocumentType.SctPermit, DocumentOwnerKind.Trailer, false)]
    [InlineData(ExpiringDocumentType.MechanicalInspection, DocumentOwnerKind.Trailer, true)]
    [InlineData(ExpiringDocumentType.MechanicalInspection, DocumentOwnerKind.Operator, false)]
    [InlineData(ExpiringDocumentType.CirculationCard, DocumentOwnerKind.Trailer, true)]
    [InlineData(ExpiringDocumentType.EnvironmentalPolicy, DocumentOwnerKind.Unit, true)]
    [InlineData(ExpiringDocumentType.EnvironmentalPolicy, DocumentOwnerKind.Operator, false)]
    public void AppliesTo_TypeAndOwner_ReturnsIfTheTypeApplies(ExpiringDocumentType documentType, DocumentOwnerKind ownerKind, bool expected)
    {
        bool applies = ExpiringDocumentRules.AppliesTo(documentType, ownerKind);
        Assert.Equal(expected, applies);
    }

    [Fact]
    public void DaysLeft_AcrossMonths_CountsTheDays()
    {
        int daysLeft = ExpiringDocumentRules.DaysLeft(new DateOnly(2027, 1, 5), new DateOnly(2026, 12, 15));
        Assert.Equal(21, daysLeft);
    }

    [Theory]
    [InlineData(31, DocumentStatus.Valid)]
    [InlineData(30, DocumentStatus.ExpiringSoon)]
    [InlineData(8, DocumentStatus.ExpiringSoon)]
    [InlineData(7, DocumentStatus.Urgent)]
    [InlineData(0, DocumentStatus.Urgent)]
    [InlineData(-1, DocumentStatus.Expired)]
    public void StatusOn_DaysLeft_GivesItsStatus(int daysLeft, DocumentStatus expected)
    {
        DateOnly today = new DateOnly(2026, 12, 15);
        DocumentStatus status = ExpiringDocumentRules.StatusOn(today.AddDays(daysLeft), today, 30, 7);
        Assert.Equal(expected, status);
    }
}
