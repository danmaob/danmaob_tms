using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Errors;
using DanmaobTms.Application.Tenancy;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class ForeignTenantWriteExceptionHandlerTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public ForeignTenantWriteExceptionHandlerTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private ForeignTenantWriteExceptionHandler GetHandler()
    {
        return Assert.Single(_factory.Services.GetServices<IExceptionHandler>().OfType<ForeignTenantWriteExceptionHandler>());
    }

    private DefaultHttpContext CreateHttpContext(MemoryStream body)
    {
        DefaultHttpContext httpContext = new DefaultHttpContext { RequestServices = _factory.Services };
        httpContext.Response.Body = body;
        return httpContext;
    }

    [Fact]
    public async Task TryHandleAsync_ForeignTenantWrite_WritesForbiddenProblem()
    {
        ForeignTenantWriteExceptionHandler handler = GetHandler();
        using MemoryStream body = new MemoryStream();
        DefaultHttpContext httpContext = CreateHttpContext(body);
        Dictionary<string, string> messages = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Localization", "es.json"))) ?? new Dictionary<string, string>();
        bool handled = await handler.TryHandleAsync(httpContext, new ForeignTenantWriteException(), CancellationToken.None);
        using JsonDocument document = JsonDocument.Parse(Encoding.UTF8.GetString(body.ToArray()));
        JsonElement root = document.RootElement;
        Assert.True(handled);
        Assert.Equal(403, httpContext.Response.StatusCode);
        Assert.StartsWith("application/problem+json", httpContext.Response.ContentType);
        Assert.Equal("cross_tenant_write", root.GetProperty("code").GetString());
        Assert.Equal(403, root.GetProperty("status").GetInt32());
        Assert.Equal(messages["Errors.CrossTenantWrite"], root.GetProperty("title").GetString());
        Assert.False(root.TryGetProperty("detail", out JsonElement _));
    }

    [Fact]
    public async Task TryHandleAsync_WrappedForeignTenantWrite_WritesForbiddenProblem()
    {
        ForeignTenantWriteExceptionHandler handler = GetHandler();
        using MemoryStream body = new MemoryStream();
        DefaultHttpContext httpContext = CreateHttpContext(body);
        InvalidOperationException exception = new InvalidOperationException("Save failed.", new ForeignTenantWriteException());
        bool handled = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);
        using JsonDocument document = JsonDocument.Parse(Encoding.UTF8.GetString(body.ToArray()));
        Assert.True(handled);
        Assert.Equal(403, httpContext.Response.StatusCode);
        Assert.Equal("cross_tenant_write", document.RootElement.GetProperty("code").GetString());
    }

    [Fact]
    public async Task TryHandleAsync_OtherException_ReturnsFalseAndWritesNothing()
    {
        ForeignTenantWriteExceptionHandler handler = GetHandler();
        using MemoryStream body = new MemoryStream();
        DefaultHttpContext httpContext = CreateHttpContext(body);
        bool handled = await handler.TryHandleAsync(httpContext, new InvalidOperationException("Other failure."), CancellationToken.None);
        Assert.False(handled);
        Assert.Equal(200, httpContext.Response.StatusCode);
        Assert.Empty(body.ToArray());
    }
}
