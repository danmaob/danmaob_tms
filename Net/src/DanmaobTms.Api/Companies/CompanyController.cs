using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Companies;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Companies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Companies;

[Route(ApiRoutes.V1 + "/company")]
public sealed class CompanyController : ControllerBase
{
    public const string NotFoundCode = "not_found";
    public const string InvalidLegalNameCode = "invalid_legal_name";
    public const string InvalidTaxRegimeCode = "invalid_tax_regime";
    public const string InvalidPostalCodeCode = "invalid_postal_code";
    public const string InvalidTimeZoneCode = "invalid_time_zone";

    private readonly ICompanyManagement _companyManagement;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public CompanyController(ICompanyManagement companyManagement, ProblemResponseWriter problemResponseWriter)
    {
        _companyManagement = companyManagement;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.CompanyView)]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        CompanyProfile? company = await _companyManagement.GetAsync(cancellationToken);

        if (company is null)
        {
            return await ProblemAsync(StatusCodes.Status404NotFound, NotFoundCode, ErrorMessageKeys.NotFound);
        }

        return Ok(company);
    }

    [HttpGet("time-zones")]
    [RequirePermission(Permissions.CompanyView)]
    public IActionResult GetTimeZones()
    {
        return Ok(CompanyTimeZones.All);
    }

    [HttpPut]
    [RequirePermission(Permissions.CompanyEdit)]
    public async Task<IActionResult> UpdateAsync([FromBody] CompanyRequest? request, CancellationToken cancellationToken)
    {
        string legalName = request?.LegalName ?? string.Empty;
        string taxRegime = request?.TaxRegime ?? string.Empty;
        string fiscalPostalCode = request?.FiscalPostalCode ?? string.Empty;
        string timeZoneId = request?.TimeZoneId ?? string.Empty;

        CompanyCommandResult result = await _companyManagement.UpdateAsync(legalName, taxRegime, fiscalPostalCode, timeZoneId, cancellationToken);

        if (result.Status != CompanyCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Company);
    }

    private async Task<IActionResult> FailureAsync(CompanyCommandStatus status)
    {
        if (status == CompanyCommandStatus.NotFound)
        {
            return await ProblemAsync(StatusCodes.Status404NotFound, NotFoundCode, ErrorMessageKeys.NotFound);
        }

        if (status == CompanyCommandStatus.InvalidLegalName)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidLegalNameCode, ErrorMessageKeys.InvalidLegalName);
        }

        if (status == CompanyCommandStatus.InvalidTaxRegime)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidTaxRegimeCode, ErrorMessageKeys.InvalidTaxRegime);
        }

        if (status == CompanyCommandStatus.InvalidPostalCode)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidPostalCodeCode, ErrorMessageKeys.InvalidPostalCode);
        }

        return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidTimeZoneCode, ErrorMessageKeys.InvalidTimeZone);
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);
        return new EmptyResult();
    }
}
