using System;
using DanmaobTms.Domain.Documents;

namespace DanmaobTms.Application.Units;

public sealed record DocumentInput(ExpiringDocumentType DocumentType, string Number, string? Issuer, DateOnly? IssuedOn, DateOnly? ExpiresOn);
