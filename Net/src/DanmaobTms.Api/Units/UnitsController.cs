using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Auditing;
using DanmaobTms.Application.Units;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Units;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Units;

[Route(ApiRoutes.V1 + "/units")]
public sealed class UnitsController : ControllerBase
{
    public const UnitOwnership MissingOwnership = 0;

    private readonly IUnitManagement _unitManagement;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public UnitsController(IUnitManagement unitManagement, ProblemResponseWriter problemResponseWriter)
    {
        _unitManagement = unitManagement;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.VehiclesView)]
    public async Task<IActionResult> ListAsync([FromQuery] string? search, [FromQuery] bool? includeInactive, [FromQuery] int? page, [FromQuery] int? pageSize, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid == false)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, UnitErrors.InvalidUnitFilterCode, ErrorMessageKeys.InvalidUnitFilter);
        }

        UnitListResult result = await _unitManagement.ListAsync(search, includeInactive ?? false, page ?? AuditPaging.FirstPage, pageSize ?? AuditPaging.DefaultPageSize, cancellationToken);

        if (result.Status != UnitCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Page);
    }

    [HttpGet("{unitId:guid}")]
    [RequirePermission(Permissions.VehiclesView)]
    public async Task<IActionResult> GetAsync(Guid unitId, CancellationToken cancellationToken)
    {
        UnitView? unit = await _unitManagement.GetAsync(unitId, cancellationToken);

        if (unit is null)
        {
            return await FailureAsync(UnitCommandStatus.NotFound);
        }

        return Ok(unit);
    }

    [HttpPost]
    [RequirePermission(Permissions.VehiclesManage)]
    public async Task<IActionResult> CreateAsync([FromBody] UnitRequest? request, CancellationToken cancellationToken)
    {
        UnitCommandResult result = await _unitManagement.CreateAsync(ToDetails(request), cancellationToken);

        if (result.Status != UnitCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return StatusCode(StatusCodes.Status201Created, result.Unit);
    }

    [HttpPut("{unitId:guid}")]
    [RequirePermission(Permissions.VehiclesManage)]
    public async Task<IActionResult> UpdateAsync(Guid unitId, [FromBody] UnitRequest? request, CancellationToken cancellationToken)
    {
        UnitCommandResult result = await _unitManagement.UpdateAsync(unitId, ToDetails(request), cancellationToken);

        if (result.Status != UnitCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Unit);
    }

    [HttpPost("{unitId:guid}/deactivate")]
    [RequirePermission(Permissions.VehiclesManage)]
    public async Task<IActionResult> DeactivateAsync(Guid unitId, CancellationToken cancellationToken)
    {
        UnitCommandResult result = await _unitManagement.DeactivateAsync(unitId, cancellationToken);

        if (result.Status != UnitCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Unit);
    }

    [HttpPost("{unitId:guid}/reactivate")]
    [RequirePermission(Permissions.VehiclesManage)]
    public async Task<IActionResult> ReactivateAsync(Guid unitId, CancellationToken cancellationToken)
    {
        UnitCommandResult result = await _unitManagement.ReactivateAsync(unitId, cancellationToken);

        if (result.Status != UnitCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Unit);
    }

    private static UnitDetails ToDetails(UnitRequest? request)
    {
        return new UnitDetails(request?.EconomicNumber ?? string.Empty, request?.Brand, request?.Model, request?.PermitType ?? string.Empty, request?.PermitNumber ?? string.Empty, request?.VehicleConfiguration ?? string.Empty, request?.WeightTons ?? 0m, request?.Plate ?? string.Empty, request?.ModelYear ?? 0, request?.LiabilityInsurer ?? string.Empty, request?.LiabilityPolicy ?? string.Empty, request?.EnvironmentalInsurer, request?.EnvironmentalPolicy, request?.Ownership ?? MissingOwnership, ToLessor(request?.Lessor));
    }

    private static UnitLessor? ToLessor(LessorRequest? lessor)
    {
        if (lessor is null)
        {
            return null;
        }

        return new UnitLessor(lessor.Name ?? string.Empty, lessor.Rfc, lessor.ForeignTaxId, lessor.TaxResidence, lessor.TransportPart ?? string.Empty);
    }

    private async Task<IActionResult> FailureAsync(UnitCommandStatus status)
    {
        UnitError error = UnitErrors.Describe(status);

        return await ProblemAsync(error.StatusCode, error.Code, error.MessageKey);
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);

        return new EmptyResult();
    }
}
