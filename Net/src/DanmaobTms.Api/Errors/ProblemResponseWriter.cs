using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace DanmaobTms.Api.Errors;

public sealed class ProblemResponseWriter
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly IStringLocalizer _localizer;

    public ProblemResponseWriter(IProblemDetailsService problemDetailsService, IStringLocalizer localizer)
    {
        _problemDetailsService = problemDetailsService;
        _localizer = localizer;
    }

    public async Task WriteAsync(HttpContext httpContext, int statusCode, string code, string messageKey)
    {
        httpContext.Response.StatusCode = statusCode;
        ProblemDetails problemDetails = new ProblemDetails { Status = statusCode, Title = _localizer[messageKey].Value };
        problemDetails.Extensions["code"] = code;
        ProblemDetailsContext context = new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = problemDetails };
        await _problemDetailsService.TryWriteAsync(context);
    }
}
