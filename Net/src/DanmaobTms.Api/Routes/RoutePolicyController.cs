using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Routes;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Routes;

[Route(ApiRoutes.V1 + "/company/route-policy")]
public sealed class RoutePolicyController : ControllerBase
{
    public const int MissingMaxStops = -1;
    private readonly IRoutePolicyManagement _routePolicyManagement;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public RoutePolicyController(IRoutePolicyManagement routePolicyManagement, ProblemResponseWriter problemResponseWriter)
    {
        _routePolicyManagement = routePolicyManagement;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.CompanyView)]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        RoutePolicySettings settings = await _routePolicyManagement.GetAsync(cancellationToken);
        return Ok(settings);
    }

    [HttpPut]
    [RequirePermission(Permissions.CompanyEdit)]
    public async Task<IActionResult> UpdateAsync([FromBody] RoutePolicyRequest? request, CancellationToken cancellationToken)
    {
        int maxStops = request?.MaxStops ?? MissingMaxStops;
        RouteCommandStatus status = await _routePolicyManagement.UpdateAsync(maxStops, cancellationToken);

        if (status != RouteCommandStatus.Succeeded)
        {
            return await FailureAsync(status);
        }

        return Ok(new RoutePolicySettings(maxStops));
    }

    private async Task<IActionResult> FailureAsync(RouteCommandStatus status)
    {
        RouteError error = RouteErrors.Describe(status);
        await _problemResponseWriter.WriteAsync(HttpContext, error.StatusCode, error.Code, error.MessageKey);
        return new EmptyResult();
    }
}
