using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace DanmaobTms.Api.Errors;

public static class ProblemDetailsCustomization
{
    public static void Apply(ProblemDetailsContext context)
    {
        if (context.ProblemDetails.Extensions.ContainsKey("code"))
        {
            return;
        }

        int statusCode = context.ProblemDetails.Status ?? context.HttpContext.Response.StatusCode;
        (string Code, string MessageKey)? error = Describe(statusCode);
        if (error is null)
        {
            return;
        }

        IStringLocalizer localizer = context.HttpContext.RequestServices.GetRequiredService<IStringLocalizer>();
        context.ProblemDetails.Status = statusCode;
        context.ProblemDetails.Title = localizer[error.Value.MessageKey].Value;
        context.ProblemDetails.Detail = null;
        context.ProblemDetails.Extensions["code"] = error.Value.Code;
    }

    private static (string Code, string MessageKey)? Describe(int statusCode)
    {
        if (statusCode == StatusCodes.Status404NotFound)
        {
            return ("not_found", ErrorMessageKeys.NotFound);
        }

        if (statusCode == StatusCodes.Status405MethodNotAllowed)
        {
            return ("method_not_allowed", ErrorMessageKeys.MethodNotAllowed);
        }

        if (statusCode == StatusCodes.Status401Unauthorized)
        {
            return ("unauthorized", ErrorMessageKeys.Unauthorized);
        }

        if (statusCode == StatusCodes.Status403Forbidden)
        {
            return ("forbidden", ErrorMessageKeys.Forbidden);
        }

        if (statusCode == StatusCodes.Status429TooManyRequests)
        {
            return ("too_many_requests", ErrorMessageKeys.TooManyRequests);
        }

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            return ("internal_error", ErrorMessageKeys.Internal);
        }

        return null;
    }
}
