using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Auditing;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Auditing;

[Route(ApiRoutes.V1 + "/audit")]
public sealed class AuditController : ControllerBase
{
    public const string InvalidAuditFilterCode = "invalid_audit_filter";
    public const string InvalidDateRangeCode = "invalid_date_range";
    public const string InvalidPageCode = "invalid_page";
    public const string CsvContentType = "text/csv";
    public const string AuditCsvFileName = "auditoria.csv";
    public const string SecurityCsvFileName = "eventos-de-seguridad.csv";

    private readonly ICompanyAuditLog _auditLog;
    private readonly ICompanySecurityLog _securityLog;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public AuditController(ICompanyAuditLog auditLog, ICompanySecurityLog securityLog, ProblemResponseWriter problemResponseWriter)
    {
        _auditLog = auditLog;
        _securityLog = securityLog;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.AuditView)]
    public async Task<IActionResult> ListAsync([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] string? entity, [FromQuery] Guid? userId, [FromQuery] AuditOperation? operation, [FromQuery] int? page, [FromQuery] int? pageSize, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid == false)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidAuditFilterCode, ErrorMessageKeys.InvalidAuditFilter);
        }

        AuditFilter filter = new AuditFilter(from, to, entity, userId, operation);

        CompanyAuditResult result = await _auditLog.ListAsync(filter, page ?? AuditPaging.FirstPage, pageSize ?? AuditPaging.DefaultPageSize, cancellationToken);

        if (result.Status != AuditQueryStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Page);
    }

    [HttpGet("csv")]
    [RequirePermission(Permissions.AuditView)]
    public async Task<IActionResult> ExportAsync([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] string? entity, [FromQuery] Guid? userId, [FromQuery] AuditOperation? operation, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid == false)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidAuditFilterCode, ErrorMessageKeys.InvalidAuditFilter);
        }

        AuditFilter filter = new AuditFilter(from, to, entity, userId, operation);

        CompanyAuditResult result = await _auditLog.ExportAsync(filter, cancellationToken);

        if (result.Status != AuditQueryStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        string csv = CompanyAuditCsv.Build(result.Page.Items);

        byte[] content = Encoding.UTF8.GetBytes(csv);

        return File(content, CsvContentType, AuditCsvFileName);
    }

    [HttpGet("security")]
    [RequirePermission(Permissions.AuditView)]
    public async Task<IActionResult> ListSecurityAsync([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? userId, [FromQuery] SecurityEventType? eventType, [FromQuery] int? page, [FromQuery] int? pageSize, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid == false)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidAuditFilterCode, ErrorMessageKeys.InvalidAuditFilter);
        }

        SecurityEventFilter filter = new SecurityEventFilter(from, to, userId, eventType);

        SecurityEventResult result = await _securityLog.ListAsync(filter, page ?? AuditPaging.FirstPage, pageSize ?? AuditPaging.DefaultPageSize, cancellationToken);

        if (result.Status != AuditQueryStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Page);
    }

    [HttpGet("security/csv")]
    [RequirePermission(Permissions.AuditView)]
    public async Task<IActionResult> ExportSecurityAsync([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] Guid? userId, [FromQuery] SecurityEventType? eventType, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid == false)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidAuditFilterCode, ErrorMessageKeys.InvalidAuditFilter);
        }

        SecurityEventFilter filter = new SecurityEventFilter(from, to, userId, eventType);

        SecurityEventResult result = await _securityLog.ExportAsync(filter, cancellationToken);

        if (result.Status != AuditQueryStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        string csv = SecurityEventCsv.Build(result.Page.Items);

        byte[] content = Encoding.UTF8.GetBytes(csv);

        return File(content, CsvContentType, SecurityCsvFileName);
    }

    private async Task<IActionResult> FailureAsync(AuditQueryStatus status)
    {
        if (status == AuditQueryStatus.InvalidPage)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidPageCode, ErrorMessageKeys.InvalidPage);
        }

        if (status == AuditQueryStatus.InvalidDateRange)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidDateRangeCode, ErrorMessageKeys.InvalidDateRange);
        }

        return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidAuditFilterCode, ErrorMessageKeys.InvalidAuditFilter);
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);

        return new EmptyResult();
    }
}
