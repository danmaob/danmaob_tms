using DanmaobTms.Api.Errors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class ProblemDetailsCustomizationTests
{
    [Fact]
    public void Apply_ServerError_SetsInternalErrorWithoutDetail()
    {
        ProblemDetailsContext context = CreateContext(StatusCodes.Status500InternalServerError);
        context.ProblemDetails.Detail = "Sensitive internal message";

        ProblemDetailsCustomization.Apply(context);

        Assert.Equal("internal_error", (string?)context.ProblemDetails.Extensions["code"]);
        Assert.Equal("Errors.Internal", context.ProblemDetails.Title);
        Assert.Null(context.ProblemDetails.Detail);
    }

    [Fact]
    public void Apply_MethodNotAllowed_SetsMethodNotAllowedCode()
    {
        ProblemDetailsContext context = CreateContext(StatusCodes.Status405MethodNotAllowed);

        ProblemDetailsCustomization.Apply(context);

        Assert.Equal("method_not_allowed", (string?)context.ProblemDetails.Extensions["code"]);
        Assert.Equal(StatusCodes.Status405MethodNotAllowed, context.ProblemDetails.Status);
    }

    [Fact]
    public void Apply_ExistingCode_KeepsIt()
    {
        ProblemDetailsContext context = CreateContext(StatusCodes.Status500InternalServerError);
        context.ProblemDetails.Extensions["code"] = "validation_failed";
        context.ProblemDetails.Title = "Existing title";

        ProblemDetailsCustomization.Apply(context);

        Assert.Equal("validation_failed", (string?)context.ProblemDetails.Extensions["code"]);
        Assert.Equal("Existing title", context.ProblemDetails.Title);
    }

    [Fact]
    public void Apply_Unauthorized_SetsUnauthorizedCode()
    {
        ProblemDetailsContext context = CreateContext(StatusCodes.Status401Unauthorized);

        ProblemDetailsCustomization.Apply(context);

        Assert.Equal("unauthorized", (string?)context.ProblemDetails.Extensions["code"]);
        Assert.Equal("Errors.Unauthorized", context.ProblemDetails.Title);
    }

    [Fact]
    public void Apply_Forbidden_SetsForbiddenCode()
    {
        ProblemDetailsContext context = CreateContext(StatusCodes.Status403Forbidden);

        ProblemDetailsCustomization.Apply(context);

        Assert.Equal("forbidden", (string?)context.ProblemDetails.Extensions["code"]);
        Assert.Equal("Errors.Forbidden", context.ProblemDetails.Title);
    }

    [Fact]
    public void Apply_TooManyRequests_SetsTooManyRequestsCode()
    {
        ProblemDetailsContext context = CreateContext(StatusCodes.Status429TooManyRequests);

        ProblemDetailsCustomization.Apply(context);

        Assert.Equal("too_many_requests", (string?)context.ProblemDetails.Extensions["code"]);
        Assert.Equal("Errors.TooManyRequests", context.ProblemDetails.Title);
    }

    private static ProblemDetailsContext CreateContext(int statusCode)
    {
        ServiceCollection services = new ServiceCollection();
        services.AddLogging();
        services.AddLocalization();
        services.AddSingleton<IStringLocalizer>(serviceProvider => serviceProvider.GetRequiredService<IStringLocalizerFactory>().Create(typeof(ProblemDetailsCustomizationTests)));
        DefaultHttpContext httpContext = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };
        httpContext.Response.StatusCode = statusCode;
        return new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = new ProblemDetails() };
    }
}
