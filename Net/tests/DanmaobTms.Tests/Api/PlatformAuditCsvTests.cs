using System;
using System.Collections.Generic;
using DanmaobTms.Api.Platform;
using DanmaobTms.Application.Platform;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class PlatformAuditCsvTests
{
    [Fact]
    public void Build_NoRecords_ReturnsOnlyTheHeader()
    {
        string csv = PlatformAuditCsv.Build(new List<PlatformAuditRecord>());
        Assert.Equal("Fecha,SuperAdmin,Entidad,IdEntidad,Operacion,ValoresAnteriores,ValoresNuevos\n", csv);
    }

    [Fact]
    public void Build_OneRecord_WritesItsLineAfterTheHeader()
    {
        PlatformAuditRecord record = new PlatformAuditRecord(Guid.Parse("7e8f9a0b-1c2d-4e3f-8a4b-5c6d7e8f9a0b"), new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero), Guid.Parse("5c6d7e8f-9a0b-4c1d-8e2f-3a4b5c6d7e8f"), "Tenant", Guid.Parse("6d7e8f9a-0b1c-4d2e-9f3a-4b5c6d7e8f9a"), "Created", null, "new values");
        string csv = PlatformAuditCsv.Build(new List<PlatformAuditRecord> { record });
        string[] lines = csv.Split('\n');
        Assert.Equal(3, lines.Length);
        Assert.Equal("2026-12-12T10:00:00.0000000+00:00,5c6d7e8f-9a0b-4c1d-8e2f-3a4b5c6d7e8f,\"Tenant\",6d7e8f9a-0b1c-4d2e-9f3a-4b5c6d7e8f9a,\"Created\",\"\",\"new values\"", lines[1]);
        Assert.Equal("", lines[2]);
    }

    [Fact]
    public void Quote_ValueWithQuotes_DoublesThem()
    {
        Assert.Equal("\"say \"\"hi\"\"\"", PlatformAuditCsv.Quote("say \"hi\""));
    }
}
