using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Auditing;
using DanmaobTms.Application.Routes;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Routes;

[Route(ApiRoutes.V1 + "/routes")]
public sealed class RoutesController : ControllerBase
{
    public const int MissingMinutes = -1;

    private readonly IRouteManagement _routeManagement;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public RoutesController(IRouteManagement routeManagement, ProblemResponseWriter problemResponseWriter)
    {
        _routeManagement = routeManagement;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.RoutesView)]
    public async Task<IActionResult> ListAsync([FromQuery] string? search, [FromQuery] bool? includeInactive, [FromQuery] int? page, [FromQuery] int? pageSize, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid == false)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, RouteErrors.InvalidRouteFilterCode, ErrorMessageKeys.InvalidRouteFilter);
        }

        RouteListResult result = await _routeManagement.ListAsync(search, includeInactive ?? false, page ?? AuditPaging.FirstPage, pageSize ?? AuditPaging.DefaultPageSize, cancellationToken);

        if (result.Status != RouteCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Page);
    }

    [HttpGet("{routeId:guid}")]
    [RequirePermission(Permissions.RoutesView)]
    public async Task<IActionResult> GetAsync(Guid routeId, CancellationToken cancellationToken)
    {
        RouteDetail? detail = await _routeManagement.GetAsync(routeId, cancellationToken);

        if (detail is null)
        {
            return await FailureAsync(RouteCommandStatus.NotFound);
        }

        return Ok(detail);
    }

    [HttpPost]
    [RequirePermission(Permissions.RoutesManage)]
    public async Task<IActionResult> CreateAsync([FromBody] RouteRequest? request, CancellationToken cancellationToken)
    {
        RouteCommandResult result = await _routeManagement.CreateAsync(ToInput(request), cancellationToken);

        if (result.Status != RouteCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return StatusCode(StatusCodes.Status201Created, result.Route);
    }

    [HttpPut("{routeId:guid}")]
    [RequirePermission(Permissions.RoutesManage)]
    public async Task<IActionResult> UpdateAsync(Guid routeId, [FromBody] RouteRequest? request, CancellationToken cancellationToken)
    {
        RouteCommandResult result = await _routeManagement.UpdateAsync(routeId, ToInput(request), cancellationToken);

        if (result.Status != RouteCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Route);
    }

    [HttpPost("{routeId:guid}/deactivate")]
    [RequirePermission(Permissions.RoutesManage)]
    public async Task<IActionResult> DeactivateAsync(Guid routeId, CancellationToken cancellationToken)
    {
        RouteCommandResult result = await _routeManagement.DeactivateAsync(routeId, cancellationToken);

        if (result.Status != RouteCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Route);
    }

    [HttpPost("{routeId:guid}/reactivate")]
    [RequirePermission(Permissions.RoutesManage)]
    public async Task<IActionResult> ReactivateAsync(Guid routeId, CancellationToken cancellationToken)
    {
        RouteCommandResult result = await _routeManagement.ReactivateAsync(routeId, cancellationToken);

        if (result.Status != RouteCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Route);
    }

    private static RouteInput ToInput(RouteRequest? request)
    {
        return new RouteInput(request?.Name ?? string.Empty, request?.Origin ?? string.Empty, request?.Destination ?? string.Empty, request?.DistanceKm, request?.DestinationTravelMinutes ?? MissingMinutes);
    }

    private async Task<IActionResult> FailureAsync(RouteCommandStatus status)
    {
        RouteError error = RouteErrors.Describe(status);

        return await ProblemAsync(error.StatusCode, error.Code, error.MessageKey);
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);

        return new EmptyResult();
    }
}
