using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using System.Text.Json;
using System.Threading;
using Microsoft.AspNetCore.Http;
using Xunit;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Api.Errors;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Diagnostics;

namespace DanmaobTms.Tests.Api;

public sealed class TenantNotResolvedExceptionHandlerTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public TenantNotResolvedExceptionHandlerTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private TenantNotResolvedExceptionHandler GetHandler()
    {
        return Assert.Single(_factory.Services.GetServices<IExceptionHandler>().OfType<TenantNotResolvedExceptionHandler>());
    }

    private DefaultHttpContext CreateHttpContext(MemoryStream body)
    {
        DefaultHttpContext httpContext = new DefaultHttpContext { RequestServices = _factory.Services };
        httpContext.Response.Body = body;
        return httpContext;
    }

    [Fact]
    public async Task TryHandleAsync_TenantNotResolved_WritesUnauthorizedProblem()
    {
        TenantNotResolvedExceptionHandler handler = GetHandler();
        using MemoryStream body = new MemoryStream();
        DefaultHttpContext httpContext = CreateHttpContext(body);
        Dictionary<string, string> messages = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Localization", "es.json"))) ?? new Dictionary<string, string>();
        bool handled = await handler.TryHandleAsync(httpContext, new TenantNotResolvedException(), CancellationToken.None);
        using JsonDocument document = JsonDocument.Parse(Encoding.UTF8.GetString(body.ToArray()));
        JsonElement root = document.RootElement;
        Assert.True(handled);
        Assert.Equal(401, httpContext.Response.StatusCode);
        Assert.StartsWith("application/problem+json", httpContext.Response.ContentType);
        Assert.Equal("tenant_not_resolved", root.GetProperty("code").GetString());
        Assert.Equal(401, root.GetProperty("status").GetInt32());
        Assert.Equal(messages["Errors.TenantNotResolved"], root.GetProperty("title").GetString());
        Assert.False(root.TryGetProperty("detail", out JsonElement _));
    }

    [Fact]
    public async Task TryHandleAsync_WrappedTenantNotResolved_WritesUnauthorizedProblem()
    {
        TenantNotResolvedExceptionHandler handler = GetHandler();
        using MemoryStream body = new MemoryStream();
        DefaultHttpContext httpContext = CreateHttpContext(body);
        InvalidOperationException exception = new InvalidOperationException("Query failed.", new TenantNotResolvedException());
        bool handled = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);
        using JsonDocument document = JsonDocument.Parse(Encoding.UTF8.GetString(body.ToArray()));
        Assert.True(handled);
        Assert.Equal(401, httpContext.Response.StatusCode);
        Assert.Equal("tenant_not_resolved", document.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task TryHandleAsync_OtherException_ReturnsFalseAndWritesNothing()
    {
        TenantNotResolvedExceptionHandler handler = GetHandler();
        using MemoryStream body = new MemoryStream();
        DefaultHttpContext httpContext = CreateHttpContext(body);
        bool handled = await handler.TryHandleAsync(httpContext, new InvalidOperationException("Other failure."), CancellationToken.None);
        Assert.False(handled);
        Assert.Equal(200, httpContext.Response.StatusCode);
        Assert.Empty(body.ToArray());
    }
}
