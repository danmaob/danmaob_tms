using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Auditing;
using DanmaobTms.Application.Customers;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Customers;

[Route(ApiRoutes.V1 + "/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly ICustomerManagement _customerManagement;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public CustomersController(ICustomerManagement customerManagement, ProblemResponseWriter problemResponseWriter)
    {
        _customerManagement = customerManagement;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.CustomersView)]
    public async Task<IActionResult> ListAsync([FromQuery] string? search, [FromQuery] bool? includeInactive, [FromQuery] int? page, [FromQuery] int? pageSize, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid == false)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, CustomerErrors.InvalidCustomerFilterCode, ErrorMessageKeys.InvalidCustomerFilter);
        }

        CustomerListResult result = await _customerManagement.ListAsync(search, includeInactive ?? false, page ?? AuditPaging.FirstPage, pageSize ?? AuditPaging.DefaultPageSize, cancellationToken);

        if (result.Status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Page);
    }

    [HttpGet("{customerId:guid}")]
    [RequirePermission(Permissions.CustomersView)]
    public async Task<IActionResult> GetAsync(Guid customerId, CancellationToken cancellationToken)
    {
        CustomerSummary? customer = await _customerManagement.GetAsync(customerId, cancellationToken);

        if (customer is null)
        {
            return await FailureAsync(CustomerCommandStatus.NotFound);
        }

        return Ok(customer);
    }

    [HttpPost]
    [RequirePermission(Permissions.CustomersManage)]
    public async Task<IActionResult> CreateAsync([FromBody] CustomerRequest? request, CancellationToken cancellationToken)
    {
        CustomerCommandResult result = await _customerManagement.CreateAsync(ToInput(request), cancellationToken);

        if (result.Status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return StatusCode(StatusCodes.Status201Created, result.Customer);
    }

    [HttpPut("{customerId:guid}")]
    [RequirePermission(Permissions.CustomersManage)]
    public async Task<IActionResult> UpdateAsync(Guid customerId, [FromBody] CustomerRequest? request, CancellationToken cancellationToken)
    {
        CustomerCommandResult result = await _customerManagement.UpdateAsync(customerId, ToInput(request), cancellationToken);

        if (result.Status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Customer);
    }

    [HttpPost("{customerId:guid}/deactivate")]
    [RequirePermission(Permissions.CustomersManage)]
    public async Task<IActionResult> DeactivateAsync(Guid customerId, CancellationToken cancellationToken)
    {
        CustomerCommandResult result = await _customerManagement.DeactivateAsync(customerId, cancellationToken);

        if (result.Status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Customer);
    }

    [HttpPost("{customerId:guid}/reactivate")]
    [RequirePermission(Permissions.CustomersManage)]
    public async Task<IActionResult> ReactivateAsync(Guid customerId, CancellationToken cancellationToken)
    {
        CustomerCommandResult result = await _customerManagement.ReactivateAsync(customerId, cancellationToken);

        if (result.Status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Customer);
    }

    private static CustomerInput ToInput(CustomerRequest? request)
    {
        return new CustomerInput(request?.Rfc ?? string.Empty, request?.LegalName ?? string.Empty, request?.TaxRegime ?? string.Empty, request?.FiscalPostalCode ?? string.Empty, request?.CfdiUse, request?.TaxResidence, request?.ForeignTaxId, request?.CreditDays);
    }

    private async Task<IActionResult> FailureAsync(CustomerCommandStatus status)
    {
        CustomerError error = CustomerErrors.Describe(status);

        return await ProblemAsync(error.StatusCode, error.Code, error.MessageKey);
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);

        return new EmptyResult();
    }
}
