using System;
using DanmaobTms.Domain.Common;

namespace DanmaobTms.Domain.Documents;

public class ExpiringDocument : TenantOwnedEntity, IAudited
{
    public ExpiringDocument(Guid tenantId, DocumentOwnerKind ownerKind, Guid ownerId, ExpiringDocumentType documentType, string number, string? issuer, DateOnly? issuedOn, DateOnly expiresOn) : base(tenantId)
    {
        if (Enum.IsDefined(ownerKind) == false)
        {
            throw new ArgumentException("The owner kind is not supported.", nameof(ownerKind));
        }

        if (ownerId == Guid.Empty)
        {
            throw new ArgumentException("A document requires the id of its owner.", nameof(ownerId));
        }

        if (Enum.IsDefined(documentType) == false)
        {
            throw new ArgumentException("The document type is not supported.", nameof(documentType));
        }

        if (ExpiringDocumentRules.AppliesTo(documentType, ownerKind) == false)
        {
            throw new ArgumentException("The document type does not apply to its owner.", nameof(documentType));
        }

        string trimmedNumber = number.Trim();

        if (ExpiringDocumentRules.IsValidNumber(trimmedNumber) == false)
        {
            throw new ArgumentException("A document number has 1 to 50 characters.", nameof(number));
        }

        string? trimmedIssuer = issuer?.Trim();

        if (ExpiringDocumentRules.IsValidIssuer(trimmedIssuer) == false)
        {
            throw new ArgumentException("An issuer is null or has 1 to 100 characters.", nameof(issuer));
        }

        if (issuedOn is not null && issuedOn.Value > expiresOn)
        {
            throw new ArgumentException("A document cannot expire before it is issued.", nameof(issuedOn));
        }

        OwnerKind = ownerKind;
        OwnerId = ownerId;
        DocumentType = documentType;
        Number = trimmedNumber;
        Issuer = trimmedIssuer;
        IssuedOn = issuedOn;
        ExpiresOn = expiresOn;
        IsCurrent = true;
    }

    protected ExpiringDocument()
    {
        Number = string.Empty;
    }

    public DocumentOwnerKind OwnerKind { get; private set; }

    public Guid OwnerId { get; private set; }

    public ExpiringDocumentType DocumentType { get; private set; }

    public string Number { get; private set; }

    public string? Issuer { get; private set; }

    public DateOnly? IssuedOn { get; private set; }

    public DateOnly ExpiresOn { get; private set; }

    public bool IsCurrent { get; private set; }

    public void MarkReplaced()
    {
        IsCurrent = false;
    }
}
