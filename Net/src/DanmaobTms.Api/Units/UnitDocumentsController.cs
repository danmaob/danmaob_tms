using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Units;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Documents;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Units;

[Route(ApiRoutes.V1 + "/units/{unitId:guid}/documents")]
public sealed class UnitDocumentsController : ControllerBase
{
    public const ExpiringDocumentType MissingDocumentType = 0;
    private readonly IUnitDocuments _unitDocuments;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public UnitDocumentsController(IUnitDocuments unitDocuments, ProblemResponseWriter problemResponseWriter)
    {
        _unitDocuments = unitDocuments;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.VehiclesView)]
    public async Task<IActionResult> ListAsync(Guid unitId, CancellationToken cancellationToken)
    {
        UnitDocumentsResult result = await _unitDocuments.ListAsync(unitId, cancellationToken);

        if (result.Status != UnitCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Documents);
    }

    [HttpPost]
    [RequirePermission(Permissions.VehiclesManage)]
    public async Task<IActionResult> RegisterAsync(Guid unitId, [FromBody] DocumentRequest? request, CancellationToken cancellationToken)
    {
        DocumentInput input = new DocumentInput(request?.DocumentType ?? MissingDocumentType, request?.Number ?? string.Empty, request?.Issuer, request?.IssuedOn, request?.ExpiresOn);

        UnitDocumentsResult result = await _unitDocuments.RegisterAsync(unitId, input, cancellationToken);

        if (result.Status != UnitCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return StatusCode(StatusCodes.Status201Created, result.Documents);
    }

    private async Task<IActionResult> FailureAsync(UnitCommandStatus status)
    {
        UnitError error = UnitErrors.Describe(status);

        await _problemResponseWriter.WriteAsync(HttpContext, error.StatusCode, error.Code, error.MessageKey);

        return new EmptyResult();
    }
}
