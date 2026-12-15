using System.Collections.Generic;
using System.Globalization;
using System.Text;
using DanmaobTms.Api.Platform;
using DanmaobTms.Application.Auditing;

namespace DanmaobTms.Api.Auditing;

public static class SecurityEventCsv
{
    public const string Header = "Fecha,Usuario,Evento,Ip";

    public static string Build(IReadOnlyList<SecurityEventRecord> records)
    {
        StringBuilder builder = new StringBuilder();
        builder.Append(Header);
        builder.Append('\n');
        foreach (SecurityEventRecord record in records)
        {
            builder.Append(record.OccurredAt.ToString("O", CultureInfo.InvariantCulture));
            builder.Append(',');
            builder.Append(record.UserId?.ToString() ?? string.Empty);
            builder.Append(',');
            builder.Append(PlatformAuditCsv.Quote(record.EventType));
            builder.Append(',');
            builder.Append(PlatformAuditCsv.Quote(record.IpAddress ?? string.Empty));
            builder.Append('\n');
        }
        return builder.ToString();
    }
}
