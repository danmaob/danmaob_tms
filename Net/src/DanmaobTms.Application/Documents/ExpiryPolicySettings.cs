using DanmaobTms.Domain.Documents;

namespace DanmaobTms.Application.Documents;

public sealed record ExpiryPolicySettings(ExpiringDocumentType DocumentType, int ExpiringSoonDays, int UrgentDays, DispatchRule DispatchRule);
