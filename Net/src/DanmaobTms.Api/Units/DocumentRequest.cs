using System;
using DanmaobTms.Domain.Documents;

namespace DanmaobTms.Api.Units;

public sealed record DocumentRequest(ExpiringDocumentType? DocumentType, string? Number, string? Issuer, DateOnly? IssuedOn, DateOnly? ExpiresOn);
