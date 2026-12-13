using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Platform;

[Route(ApiRoutes.V1 + "/platform/companies")]
public sealed class PlatformCompaniesController : ControllerBase
{
    public const string InvalidRfcCode = "invalid_rfc";
    public const string InvalidLegalNameCode = "invalid_legal_name";
    public const string InvalidPostalCodeCode = "invalid_postal_code";
    public const string InvalidSeriesCode = "invalid_series";
    public const string InvalidEmailCode = "invalid_email";
    public const string InvalidAdministratorNameCode = "invalid_administrator_name";
    public const string RfcTakenCode = "rfc_taken";
    public const string EmailTakenCode = "email_taken";

    private readonly ICompanyOnboarding _companyOnboarding;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public PlatformCompaniesController(ICompanyOnboarding companyOnboarding, ProblemResponseWriter problemResponseWriter)
    {
        _companyOnboarding = companyOnboarding;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpPost]
    [RequirePlatformPermission(PlatformPermissions.TenantsManage)]
    public async Task<IActionResult> CreateAsync([FromBody] CompanyOnboardingRequest? request, CancellationToken cancellationToken)
    {
        CompanyOnboardingInput input = ToInput(request);
        string? ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        CompanyOnboardingResult result = await _companyOnboarding.CreateAsync(input, ipAddress, cancellationToken);

        if (result.Status != CompanyOnboardingStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return StatusCode(StatusCodes.Status201Created, new CompanyOnboardingResponse(result.TenantId));
    }

    private static CompanyOnboardingInput ToInput(CompanyOnboardingRequest? request)
    {
        return new CompanyOnboardingInput(request?.Rfc ?? string.Empty, request?.LegalName ?? string.Empty, request?.PostalCode ?? string.Empty, request?.ServiceOrderSeries ?? string.Empty, request?.TripSeries ?? string.Empty, request?.InvoiceSeries ?? string.Empty, request?.AdministratorEmail ?? string.Empty, request?.AdministratorName ?? string.Empty);
    }

    private async Task<IActionResult> FailureAsync(CompanyOnboardingStatus status)
    {
        if (status == CompanyOnboardingStatus.InvalidRfc)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidRfcCode, ErrorMessageKeys.InvalidRfc);
        }
        if (status == CompanyOnboardingStatus.InvalidLegalName)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidLegalNameCode, ErrorMessageKeys.InvalidLegalName);
        }
        if (status == CompanyOnboardingStatus.InvalidPostalCode)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidPostalCodeCode, ErrorMessageKeys.InvalidPostalCode);
        }
        if (status == CompanyOnboardingStatus.InvalidSeries)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidSeriesCode, ErrorMessageKeys.InvalidSeries);
        }
        if (status == CompanyOnboardingStatus.InvalidEmail)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidEmailCode, ErrorMessageKeys.InvalidEmail);
        }
        if (status == CompanyOnboardingStatus.InvalidAdministratorName)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidAdministratorNameCode, ErrorMessageKeys.InvalidAdministratorName);
        }
        if (status == CompanyOnboardingStatus.RfcTaken)
        {
            return await ProblemAsync(StatusCodes.Status409Conflict, RfcTakenCode, ErrorMessageKeys.RfcTaken);
        }
        return await ProblemAsync(StatusCodes.Status409Conflict, EmailTakenCode, ErrorMessageKeys.EmailTaken);
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);
        return new EmptyResult();
    }
}
