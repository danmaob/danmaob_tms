using System;
using DanmaobTms.Domain.Common;
using DanmaobTms.Domain.Documents;
using Xunit;

namespace DanmaobTms.Tests.Domain.Documents;

public sealed class ExpiringDocumentTests
{
    private static readonly Guid TenantId = Guid.Parse("7c8d9e0f-1a2b-4c3d-8e4f-5a6b7c8d9e0f");
    private static readonly Guid UnitId = Guid.Parse("8d9e0f1a-2b3c-4d4e-9f5a-6b7c8d9e0f1a");

    [Fact]
    public void Constructor_ValidData_KeepsTheDocumentAsCurrent()
    {
        ExpiringDocument document = new ExpiringDocument(TenantId, DocumentOwnerKind.Unit, UnitId, ExpiringDocumentType.CivilLiabilityPolicy, " POL-154647 ", " Seguros del Centro ", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        Assert.Equal(TenantId, document.TenantId);
        Assert.Equal(DocumentOwnerKind.Unit, document.OwnerKind);
        Assert.Equal(UnitId, document.OwnerId);
        Assert.Equal(ExpiringDocumentType.CivilLiabilityPolicy, document.DocumentType);
        Assert.Equal("POL-154647", document.Number);
        Assert.Equal("Seguros del Centro", document.Issuer);
        Assert.Equal(new DateOnly(2026, 1, 1), document.IssuedOn);
        Assert.Equal(new DateOnly(2026, 12, 31), document.ExpiresOn);
        Assert.True(document.IsCurrent);
    }

    [Fact]
    public void Constructor_UndefinedOwnerKind_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new ExpiringDocument(TenantId, (DocumentOwnerKind)99, UnitId, ExpiringDocumentType.SctPermit, "TPAF01-1", null, null, new DateOnly(2026, 12, 31)));
        Assert.Equal("ownerKind", exception.ParamName);
        Assert.StartsWith("The owner kind is not supported.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyOwner_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new ExpiringDocument(TenantId, DocumentOwnerKind.Unit, Guid.Empty, ExpiringDocumentType.SctPermit, "TPAF01-1", null, null, new DateOnly(2026, 12, 31)));
        Assert.Equal("ownerId", exception.ParamName);
        Assert.StartsWith("A document requires the id of its owner.", exception.Message);
    }

    [Fact]
    public void Constructor_TypeThatDoesNotApply_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new ExpiringDocument(TenantId, DocumentOwnerKind.Unit, UnitId, ExpiringDocumentType.FederalLicense, "LIC-1", null, null, new DateOnly(2026, 12, 31)));
        Assert.Equal("documentType", exception.ParamName);
        Assert.StartsWith("The document type does not apply to its owner.", exception.Message);
    }

    [Fact]
    public void Constructor_BlankNumber_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new ExpiringDocument(TenantId, DocumentOwnerKind.Unit, UnitId, ExpiringDocumentType.SctPermit, "   ", null, null, new DateOnly(2026, 12, 31)));
        Assert.Equal("number", exception.ParamName);
        Assert.StartsWith("A document number has 1 to 50 characters.", exception.Message);
    }

    [Fact]
    public void Constructor_BlankIssuer_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new ExpiringDocument(TenantId, DocumentOwnerKind.Unit, UnitId, ExpiringDocumentType.SctPermit, "TPAF01-1", "   ", null, new DateOnly(2026, 12, 31)));
        Assert.Equal("issuer", exception.ParamName);
        Assert.StartsWith("An issuer is null or has 1 to 100 characters.", exception.Message);
    }

    [Fact]
    public void Constructor_ExpiresBeforeItIsIssued_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new ExpiringDocument(TenantId, DocumentOwnerKind.Unit, UnitId, ExpiringDocumentType.SctPermit, "TPAF01-1", null, new DateOnly(2027, 1, 1), new DateOnly(2026, 12, 31)));
        Assert.Equal("issuedOn", exception.ParamName);
        Assert.StartsWith("A document cannot expire before it is issued.", exception.Message);
    }

    [Fact]
    public void MarkReplaced_CurrentDocument_IsNoLongerCurrent()
    {
        ExpiringDocument document = new ExpiringDocument(TenantId, DocumentOwnerKind.Trailer, UnitId, ExpiringDocumentType.CirculationCard, "TC-1", null, null, new DateOnly(2026, 12, 31));
        document.MarkReplaced();
        Assert.False(document.IsCurrent);
    }

    [Fact]
    public void ExpiringDocument_IsAudited()
    {
        ExpiringDocument document = new ExpiringDocument(TenantId, DocumentOwnerKind.Operator, UnitId, ExpiringDocumentType.FederalLicense, "LIC-1", null, null, new DateOnly(2026, 12, 31));
        Assert.IsAssignableFrom<IAudited>(document);
    }
}
