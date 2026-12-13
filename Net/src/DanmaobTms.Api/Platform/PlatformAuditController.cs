using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Platform;

[Route(ApiRoutes.V1 + "/platform/audit")]
public sealed class PlatformAuditController : ControllerBase
{
    public const string CsvContentType = "text/csv";
    public const string CsvFileName = "auditoria-plataforma.csv";
    private readonly IPlatformAuditLog _platformAuditLog;

    public PlatformAuditController(IPlatformAuditLog platformAuditLog)
    {
        _platformAuditLog = platformAuditLog;
    }

    [HttpGet]
    [RequirePlatformPermission(PlatformPermissions.AuditRead)]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<PlatformAuditRecord> records = await _platformAuditLog.ListAsync(cancellationToken);
        return Ok(records);
    }

    [HttpGet("csv")]
    [RequirePlatformPermission(PlatformPermissions.AuditRead)]
    public async Task<IActionResult> ExportAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<PlatformAuditRecord> records = await _platformAuditLog.ListAsync(cancellationToken);
        string csv = PlatformAuditCsv.Build(records);
        byte[] content = Encoding.UTF8.GetBytes(csv);
        return File(content, CsvContentType, CsvFileName);
    }
}
