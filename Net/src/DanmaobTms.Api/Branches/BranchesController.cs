using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Branches;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Branches;

[Route(ApiRoutes.V1 + "/branches")]
public sealed class BranchesController : ControllerBase
{
    public const string NotFoundCode = "not_found";
    public const string InvalidBranchNameCode = "invalid_branch_name";
    public const string InvalidPostalCodeCode = "invalid_postal_code";
    public const string InvalidAddressCode = "invalid_address";
    public const string InvalidSeriesCode = "invalid_series";
    public const string BranchNameTakenCode = "branch_name_taken";
    public const string SeriesTakenCode = "series_taken";
    public const string MainBranchCode = "main_branch";
    private readonly IBranchManagement _branchManagement;
    private readonly ProblemResponseWriter _problemResponseWriter;
    public BranchesController(IBranchManagement branchManagement, ProblemResponseWriter problemResponseWriter)
    {
        _branchManagement = branchManagement;
        _problemResponseWriter = problemResponseWriter;
    }
    [HttpGet]
    [RequirePermission(Permissions.BranchesView)]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<BranchSummary> branches = await _branchManagement.ListAsync(cancellationToken);
        return Ok(branches);
    }
    [HttpPost]
    [RequirePermission(Permissions.BranchesManage)]
    public async Task<IActionResult> CreateAsync([FromBody] BranchRequest? request, CancellationToken cancellationToken)
    {
        BranchInput input = ToInput(request);
        BranchCommandResult result = await _branchManagement.CreateAsync(input, cancellationToken);
        if (result.Status != BranchCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }
        return StatusCode(StatusCodes.Status201Created, result.Branch);
    }
    [HttpPut("{branchId:guid}")]
    [RequirePermission(Permissions.BranchesManage)]
    public async Task<IActionResult> UpdateAsync(Guid branchId, [FromBody] BranchRequest? request, CancellationToken cancellationToken)
    {
        BranchInput input = ToInput(request);
        BranchCommandResult result = await _branchManagement.UpdateAsync(branchId, input, cancellationToken);
        if (result.Status != BranchCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }
        return Ok(result.Branch);
    }
    [HttpDelete("{branchId:guid}")]
    [RequirePermission(Permissions.BranchesManage)]
    public async Task<IActionResult> DeactivateAsync(Guid branchId, CancellationToken cancellationToken)
    {
        BranchCommandResult result = await _branchManagement.DeactivateAsync(branchId, cancellationToken);
        if (result.Status != BranchCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }
        return NoContent();
    }
    private static BranchInput ToInput(BranchRequest? request)
    {
        return new BranchInput(request?.Name ?? string.Empty, request?.PostalCode ?? string.Empty, request?.Street, request?.ExteriorNumber, request?.InteriorNumber, request?.Neighborhood, request?.Municipality, request?.State, request?.ServiceOrderSeries ?? string.Empty, request?.TripSeries ?? string.Empty, request?.InvoiceSeries ?? string.Empty);
    }
    private async Task<IActionResult> FailureAsync(BranchCommandStatus status)
    {
        if (status == BranchCommandStatus.NotFound)
        {
            return await ProblemAsync(StatusCodes.Status404NotFound, NotFoundCode, ErrorMessageKeys.NotFound);
        }
        if (status == BranchCommandStatus.InvalidName)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidBranchNameCode, ErrorMessageKeys.InvalidBranchName);
        }
        if (status == BranchCommandStatus.InvalidPostalCode)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidPostalCodeCode, ErrorMessageKeys.InvalidPostalCode);
        }
        if (status == BranchCommandStatus.InvalidAddress)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidAddressCode, ErrorMessageKeys.InvalidAddress);
        }
        if (status == BranchCommandStatus.InvalidSeries)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidSeriesCode, ErrorMessageKeys.InvalidSeries);
        }
        if (status == BranchCommandStatus.NameTaken)
        {
            return await ProblemAsync(StatusCodes.Status409Conflict, BranchNameTakenCode, ErrorMessageKeys.BranchNameTaken);
        }
        if (status == BranchCommandStatus.SeriesTaken)
        {
            return await ProblemAsync(StatusCodes.Status409Conflict, SeriesTakenCode, ErrorMessageKeys.SeriesTaken);
        }
        return await ProblemAsync(StatusCodes.Status409Conflict, MainBranchCode, ErrorMessageKeys.MainBranch);
    }
    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);
        return new EmptyResult();
    }
}
