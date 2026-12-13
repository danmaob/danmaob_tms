using System.Collections.Generic;
using System.Globalization;
using System.Text;
using DanmaobTms.Application.Platform;

namespace DanmaobTms.Api.Platform;

public static class PlatformAuditCsv
{
    public const string Header = "Fecha,SuperAdmin,Entidad,IdEntidad,Operacion,ValoresAnteriores,ValoresNuevos";

    public static string Build(IReadOnlyList<PlatformAuditRecord> records)
    {
        StringBuilder builder = new StringBuilder();
        builder.Append(Header);
        builder.Append('\n');
        foreach (PlatformAuditRecord record in records)
        {
            builder.Append(record.OccurredAt.ToString("O", CultureInfo.InvariantCulture));
            builder.Append(',');
            builder.Append(record.PlatformAdminId.ToString());
            builder.Append(',');
            builder.Append(Quote(record.EntityName));
            builder.Append(',');
            builder.Append(record.EntityId.ToString());
            builder.Append(',');
            builder.Append(Quote(record.Operation));
            builder.Append(',');
            builder.Append(Quote(record.OldValues ?? string.Empty));
            builder.Append(',');
            builder.Append(Quote(record.NewValues ?? string.Empty));
            builder.Append('\n');
        }
        return builder.ToString();
    }

    public static string Quote(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
