using System.Collections.Generic;
using System.Globalization;
using System.Text;
using DanmaobTms.Api.Platform;
using DanmaobTms.Application.Auditing;

namespace DanmaobTms.Api.Auditing;

public static class CompanyAuditCsv
{
    public const string Header = "Fecha,Usuario,Entidad,IdEntidad,Operacion,ValoresAnteriores,ValoresNuevos";

    public static string Build(IReadOnlyList<CompanyAuditRecord> records)
    {
        StringBuilder builder = new StringBuilder();
        builder.Append(Header);
        builder.Append('\n');
        foreach (CompanyAuditRecord record in records)
        {
            builder.Append(record.OccurredAt.ToString("O", CultureInfo.InvariantCulture));
            builder.Append(',');
            builder.Append(record.UserId?.ToString() ?? string.Empty);
            builder.Append(',');
            builder.Append(PlatformAuditCsv.Quote(record.EntityName));
            builder.Append(',');
            builder.Append(record.EntityId.ToString());
            builder.Append(',');
            builder.Append(PlatformAuditCsv.Quote(record.Operation));
            builder.Append(',');
            builder.Append(PlatformAuditCsv.Quote(record.OldValues ?? string.Empty));
            builder.Append(',');
            builder.Append(PlatformAuditCsv.Quote(record.NewValues ?? string.Empty));
            builder.Append('\n');
        }
        return builder.ToString();
    }
}
