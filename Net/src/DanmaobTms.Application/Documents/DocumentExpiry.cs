using System;
using DanmaobTms.Domain.Documents;

namespace DanmaobTms.Application.Documents;

public sealed record DocumentExpiry(Guid DocumentId, DocumentOwnerKind OwnerKind, Guid OwnerId, ExpiringDocumentType DocumentType, string Number, DateOnly ExpiresOn, int DaysLeft, DocumentStatus Status, DispatchRule DispatchRule);
