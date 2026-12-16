using System;

namespace DanmaobTms.Domain.Documents;

public static class ExpiringDocumentRules
{
    public const int CodeMaxLength = 30;
    public const int NumberMaxLength = 50;
    public const int IssuerMaxLength = 100;
    public const int DefaultExpiringSoonDays = 30;
    public const int DefaultUrgentDays = 7;
    public const int MaxThresholdDays = 365;

    public static bool IsValidNumber(string number)
    {
        return number.Length > 0 && number.Length <= NumberMaxLength;
    }

    public static bool IsValidIssuer(string? issuer)
    {
        if (issuer is null)
        {
            return true;
        }

        return issuer.Length > 0 && issuer.Length <= IssuerMaxLength;
    }

    public static bool IsValidThresholds(int expiringSoonDays, int urgentDays)
    {
        return urgentDays >= 0 && urgentDays <= expiringSoonDays && expiringSoonDays <= MaxThresholdDays;
    }

    public static bool AppliesTo(ExpiringDocumentType documentType, DocumentOwnerKind ownerKind)
    {
        if (documentType == ExpiringDocumentType.FederalLicense)
        {
            return ownerKind == DocumentOwnerKind.Operator;
        }

        if (documentType == ExpiringDocumentType.MechanicalInspection)
        {
            return ownerKind != DocumentOwnerKind.Operator;
        }

        if (documentType == ExpiringDocumentType.CirculationCard)
        {
            return ownerKind != DocumentOwnerKind.Operator;
        }

        return ownerKind == DocumentOwnerKind.Unit;
    }

    public static int DaysLeft(DateOnly expiresOn, DateOnly today)
    {
        return expiresOn.DayNumber - today.DayNumber;
    }

    public static DocumentStatus StatusOn(DateOnly expiresOn, DateOnly today, int expiringSoonDays, int urgentDays)
    {
        int daysLeft = DaysLeft(expiresOn, today);

        if (daysLeft < 0)
        {
            return DocumentStatus.Expired;
        }

        if (daysLeft <= urgentDays)
        {
            return DocumentStatus.Urgent;
        }

        if (daysLeft <= expiringSoonDays)
        {
            return DocumentStatus.ExpiringSoon;
        }

        return DocumentStatus.Valid;
    }
}
