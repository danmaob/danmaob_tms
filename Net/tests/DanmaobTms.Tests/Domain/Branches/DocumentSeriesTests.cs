using System;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Common;
using Xunit;

namespace DanmaobTms.Tests.Domain.Branches;

public sealed class DocumentSeriesTests
{
    private static readonly Guid TenantA = Guid.Parse("6f7a8b9c-0d1e-4f2a-8b3c-4d5e6f7a8b9c");

    [Fact]
    public void Constructor_ValidData_StartsAtFolioOne()
    {
        Branch branch = new Branch(TenantA, "Matriz", true, "36500");
        DocumentSeries documentSeries = new DocumentSeries(branch, DocumentType.Trip, "V");
        Assert.Equal(TenantA, documentSeries.TenantId);
        Assert.Equal(branch.Id, documentSeries.BranchId);
        Assert.Equal(DocumentType.Trip, documentSeries.DocumentType);
        Assert.Equal("V", documentSeries.Series);
        Assert.Equal(1L, documentSeries.NextFolio);
    }

    [Fact]
    public void Constructor_UndefinedDocumentType_ThrowsArgumentException()
    {
        Branch branch = new Branch(TenantA, "Matriz", true, "36500");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new DocumentSeries(branch, (DocumentType)9, "V"));
        Assert.Equal("documentType", exception.ParamName);
        Assert.StartsWith("The document type is not supported.", exception.Message);
    }

    [Fact]
    public void Constructor_InvalidSeries_ThrowsArgumentException()
    {
        Branch branch = new Branch(TenantA, "Matriz", true, "36500");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new DocumentSeries(branch, DocumentType.Trip, "O-S"));
        Assert.Equal("series", exception.ParamName);
        Assert.StartsWith("A series has 1 to 10 letters or digits.", exception.Message);
    }

    [Fact]
    public void TakeFolio_TwoTimes_ReturnsConsecutiveFolios()
    {
        Branch branch = new Branch(TenantA, "Matriz", true, "36500");
        DocumentSeries documentSeries = new DocumentSeries(branch, DocumentType.ServiceOrder, "OS");
        long firstFolio = documentSeries.TakeFolio();
        long secondFolio = documentSeries.TakeFolio();
        Assert.Equal(1L, firstFolio);
        Assert.Equal(2L, secondFolio);
        Assert.Equal(3L, documentSeries.NextFolio);
    }

    [Fact]
    public void ChangeSeries_ValidSeries_KeepsTheNextFolio()
    {
        Branch branch = new Branch(TenantA, "Matriz", true, "36500");
        DocumentSeries documentSeries = new DocumentSeries(branch, DocumentType.Invoice, "A");
        documentSeries.TakeFolio();
        documentSeries.ChangeSeries("F");
        Assert.Equal("F", documentSeries.Series);
        Assert.Equal(2L, documentSeries.NextFolio);
    }

    [Fact]
    public void ChangeSeries_InvalidSeries_ThrowsArgumentExceptionAndKeepsTheSeries()
    {
        Branch branch = new Branch(TenantA, "Matriz", true, "36500");
        DocumentSeries documentSeries = new DocumentSeries(branch, DocumentType.Invoice, "A");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => documentSeries.ChangeSeries(""));
        Assert.Equal("series", exception.ParamName);
        Assert.Equal("A", documentSeries.Series);
    }

    [Fact]
    public void DocumentSeries_IsAuditedAndOwnedByACompany()
    {
        Assert.True(typeof(IAudited).IsAssignableFrom(typeof(DocumentSeries)));
        Assert.True(typeof(ITenantOwned).IsAssignableFrom(typeof(DocumentSeries)));
    }
}
