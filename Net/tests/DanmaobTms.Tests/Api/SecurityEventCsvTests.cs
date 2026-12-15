using System;
using System.Collections.Generic;
using DanmaobTms.Api.Auditing;
using DanmaobTms.Application.Auditing;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class SecurityEventCsvTests
{
    [Fact]
    public void Build_OneEvent_WritesItsLineAfterTheHeader()
    {
        SecurityEventRecord record = new SecurityEventRecord(Guid.Parse("5e6f7a8b-9c0d-4e1f-8a2b-3c4d5e6f7a8b"), new DateTimeOffset(2026, 1, 10, 12, 0, 0, TimeSpan.FromHours(-6)), Guid.Parse("6f7a8b9c-0d1e-4f2a-9b3c-4d5e6f7a8b9c"), "LoginFailed", "10.0.0.1");
        string csv = SecurityEventCsv.Build(new List<SecurityEventRecord> { record });
        string[] lines = csv.Split('\n');
        Assert.Equal(3, lines.Length);
        Assert.Equal("Fecha,Usuario,Evento,Ip", lines[0]);
        Assert.Equal("2026-01-10T12:00:00.0000000-06:00,6f7a8b9c-0d1e-4f2a-9b3c-4d5e6f7a8b9c,\"LoginFailed\",\"10.0.0.1\"", lines[1]);
        Assert.Equal("", lines[2]);
    }
}
