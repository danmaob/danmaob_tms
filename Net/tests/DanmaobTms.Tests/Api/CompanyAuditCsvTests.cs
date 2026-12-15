using System;
using System.Collections.Generic;
using DanmaobTms.Api.Auditing;
using DanmaobTms.Application.Auditing;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class CompanyAuditCsvTests
{
    [Fact]
    public void Build_NoRecords_ReturnsOnlyTheHeader()
    {
        string csv = CompanyAuditCsv.Build(new List<CompanyAuditRecord>());
        Assert.Equal("Fecha,Usuario,Entidad,IdEntidad,Operacion,ValoresAnteriores,ValoresNuevos\n", csv);
    }

    [Fact]
    public void Build_OneRecord_WritesTheLocalTimeAndTheQuotedValues()
    {
        CompanyAuditRecord record = new CompanyAuditRecord(Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d"), new DateTimeOffset(2026, 1, 10, 12, 0, 0, TimeSpan.FromHours(-6)), null, "Role", Guid.Parse("2b3c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e"), "Modified", "{\"Name\":\"Trafico\"}", null);
        string csv = CompanyAuditCsv.Build(new List<CompanyAuditRecord> { record });
        string[] lines = csv.Split('\n');
        Assert.Equal(3, lines.Length);
        Assert.Equal("2026-01-10T12:00:00.0000000-06:00,,\"Role\",2b3c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e,\"Modified\",\"{\"\"Name\"\":\"\"Trafico\"\"}\",\"\"", lines[1]);
        Assert.Equal("", lines[2]);
    }
}
