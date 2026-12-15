using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Tenancy;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace DanmaobTms.Api.Errors;

public sealed class ForeignTenantWriteExceptionHandler : IExceptionHandler
{
    public const string Code = "cross_tenant_write";

    private readonly ProblemResponseWriter _problemResponseWriter;

    private readonly ILogger<ForeignTenantWriteExceptionHandler> _logger;

    public ForeignTenantWriteExceptionHandler(ProblemResponseWriter problemResponseWriter, ILogger<ForeignTenantWriteExceptionHandler> logger)
    {
        _problemResponseWriter = problemResponseWriter;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception.GetBaseException() is not ForeignTenantWriteException)
        {
            return false;
        }

        _logger.LogWarning("A request tried to save data of another company.");

        await _problemResponseWriter.WriteAsync(httpContext, StatusCodes.Status403Forbidden, Code, ErrorMessageKeys.CrossTenantWrite);

        return true;
    }
}
