using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DanmaobTms.Api.Errors;

public sealed class TenantNotResolvedExceptionHandler : IExceptionHandler
{
    public const string Code = "tenant_not_resolved";

    private readonly IProblemDetailsService _problemDetailsService;
    private readonly IStringLocalizer _localizer;
    private readonly ILogger<TenantNotResolvedExceptionHandler> _logger;

    public TenantNotResolvedExceptionHandler(IProblemDetailsService problemDetailsService, IStringLocalizer localizer, ILogger<TenantNotResolvedExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _localizer = localizer;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (!IsTenantNotResolved(exception))
        {
            return false;
        }

        _logger.LogWarning("A request reached company data without a resolved active tenant.");

        httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;

        ProblemDetails problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = _localizer[ErrorMessageKeys.TenantNotResolved].Value
        };

        problemDetails.Extensions["code"] = Code;

        ProblemDetailsContext context = new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails
        };

        await _problemDetailsService.TryWriteAsync(context);

        return true;
    }

    private static bool IsTenantNotResolved(Exception exception)
    {
        Exception? current = exception;

        while (current is not null)
        {
            if (current is DanmaobTms.Application.Tenancy.TenantNotResolvedException)
            {
                return true;
            }

            current = current.InnerException;
        }

        return false;
    }
}
