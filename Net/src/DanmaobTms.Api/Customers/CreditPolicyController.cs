using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Customers;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Customers;

[Route(ApiRoutes.V1 + "/company/credit-policy")]
public sealed class CreditPolicyController : ControllerBase
{
    public const int MissingCreditDays = -1;
    private readonly ICreditPolicyManagement _creditPolicyManagement;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public CreditPolicyController(ICreditPolicyManagement creditPolicyManagement, ProblemResponseWriter problemResponseWriter)
    {
        _creditPolicyManagement = creditPolicyManagement;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.CompanyView)]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        CreditPolicySettings settings = await _creditPolicyManagement.GetAsync(cancellationToken);
        return Ok(settings);
    }

    [HttpPut]
    [RequirePermission(Permissions.CompanyEdit)]
    public async Task<IActionResult> UpdateAsync([FromBody] CreditPolicyRequest? request, CancellationToken cancellationToken)
    {
        int defaultCreditDays = request?.DefaultCreditDays ?? MissingCreditDays;
        CustomerCommandStatus status = await _creditPolicyManagement.UpdateAsync(defaultCreditDays, cancellationToken);
        if (status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(status);
        }
        return Ok(new CreditPolicySettings(defaultCreditDays));
    }

    private async Task<IActionResult> FailureAsync(CustomerCommandStatus status)
    {
        CustomerError error = CustomerErrors.Describe(status);
        await _problemResponseWriter.WriteAsync(HttpContext, error.StatusCode, error.Code, error.MessageKey);
        return new EmptyResult();
    }
}
