using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Routes;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Routes;

[Route(ApiRoutes.V1 + "/routes/{routeId:guid}/stops")]
public sealed class RouteStopsController : ControllerBase
{
    private readonly IRouteStops _routeStops;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public RouteStopsController(IRouteStops routeStops, ProblemResponseWriter problemResponseWriter)
    {
        _routeStops = routeStops;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpPut]
    [RequirePermission(Permissions.RoutesManage)]
    public async Task<IActionResult> ReplaceAsync(Guid routeId, [FromBody] RouteStopsRequest? request, CancellationToken cancellationToken)
    {
        if (request?.Stops is null)
        {
            return await FailureAsync(RouteCommandStatus.InvalidStop);
        }

        List<StopInput> stops = request.Stops.Select(ToInput).ToList();
        StopsCommandResult result = await _routeStops.ReplaceAsync(routeId, stops, cancellationToken);

        if (result.Status != RouteCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Detail);
    }

    private static StopInput ToInput(StopRequest? stop)
    {
        return new StopInput(stop?.Name ?? string.Empty, stop?.TravelMinutes ?? RoutesController.MissingMinutes, stop?.DwellMinutes ?? RoutesController.MissingMinutes);
    }

    private async Task<IActionResult> FailureAsync(RouteCommandStatus status)
    {
        RouteError error = RouteErrors.Describe(status);
        await _problemResponseWriter.WriteAsync(HttpContext, error.StatusCode, error.Code, error.MessageKey);
        return new EmptyResult();
    }
}
