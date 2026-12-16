using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Documents;

public class ExpiryPolicy : TenantOwnedEntity, IAudited
{
    public ExpiryPolicy(Guid tenantId, ExpiringDocumentType documentType, int expiringSoonDays, int urgentDays, DispatchRule dispatchRule) : base(tenantId)
    {
        if (Enum.IsDefined(documentType) == false)
        {
            throw new ArgumentException("The document type is not supported.", nameof(documentType));
        }

        if (ExpiringDocumentRules.IsValidThresholds(expiringSoonDays, urgentDays) == false)
        {
            throw new ArgumentException("The urgent days go from 0 to the expiring soon days, and these up to 365.", nameof(expiringSoonDays));
        }

        if (Enum.IsDefined(dispatchRule) == false)
        {
            throw new ArgumentException("The dispatch rule is not supported.", nameof(dispatchRule));
        }

        DocumentType = documentType;
        ExpiringSoonDays = expiringSoonDays;
        UrgentDays = urgentDays;
        DispatchRule = dispatchRule;
    }

    protected ExpiryPolicy()
    {
    }

    public ExpiringDocumentType DocumentType { get; private set; }

    public int ExpiringSoonDays { get; private set; }

    public int UrgentDays { get; private set; }

    public DispatchRule DispatchRule { get; private set; }

    public void Update(int expiringSoonDays, int urgentDays, DispatchRule dispatchRule)
    {
        if (ExpiringDocumentRules.IsValidThresholds(expiringSoonDays, urgentDays) == false)
        {
            throw new ArgumentException("The urgent days go from 0 to the expiring soon days, and these up to 365.", nameof(expiringSoonDays));
        }

        if (Enum.IsDefined(dispatchRule) == false)
        {
            throw new ArgumentException("The dispatch rule is not supported.", nameof(dispatchRule));
        }

        ExpiringSoonDays = expiringSoonDays;
        UrgentDays = urgentDays;
        DispatchRule = dispatchRule;
    }
}
