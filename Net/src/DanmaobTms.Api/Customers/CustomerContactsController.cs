using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Customers;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Customers;

[Route(ApiRoutes.V1 + "/customers/{customerId:guid}/contacts")]
public sealed class CustomerContactsController : ControllerBase
{
    private readonly ICustomerContacts _customerContacts;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public CustomerContactsController(ICustomerContacts customerContacts, ProblemResponseWriter problemResponseWriter)
    {
        _customerContacts = customerContacts;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.CustomersView)]
    public async Task<IActionResult> ListAsync(Guid customerId, CancellationToken cancellationToken)
    {
        IReadOnlyList<ContactSummary>? contacts = await _customerContacts.ListAsync(customerId, cancellationToken);

        if (contacts is null)
        {
            return await FailureAsync(CustomerCommandStatus.NotFound);
        }

        return Ok(contacts);
    }

    [HttpPost]
    [RequirePermission(Permissions.CustomersManage)]
    public async Task<IActionResult> CreateAsync(Guid customerId, [FromBody] ContactRequest? request, CancellationToken cancellationToken)
    {
        ContactCommandResult result = await _customerContacts.CreateAsync(customerId, ToInput(request), cancellationToken);

        if (result.Status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return StatusCode(StatusCodes.Status201Created, result.Contact);
    }

    [HttpPut("{contactId:guid}")]
    [RequirePermission(Permissions.CustomersManage)]
    public async Task<IActionResult> UpdateAsync(Guid customerId, Guid contactId, [FromBody] ContactRequest? request, CancellationToken cancellationToken)
    {
        ContactCommandResult result = await _customerContacts.UpdateAsync(customerId, contactId, ToInput(request), cancellationToken);

        if (result.Status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Contact);
    }

    [HttpDelete("{contactId:guid}")]
    [RequirePermission(Permissions.CustomersManage)]
    public async Task<IActionResult> DeleteAsync(Guid customerId, Guid contactId, CancellationToken cancellationToken)
    {
        CustomerCommandStatus status = await _customerContacts.DeleteAsync(customerId, contactId, cancellationToken);

        if (status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(status);
        }

        return NoContent();
    }

    private static ContactInput ToInput(ContactRequest? request)
    {
        return new ContactInput(request?.Name ?? string.Empty, request?.Email, request?.Phone, request?.IsBilling ?? false);
    }

    private async Task<IActionResult> FailureAsync(CustomerCommandStatus status)
    {
        CustomerError error = CustomerErrors.Describe(status);
        await _problemResponseWriter.WriteAsync(HttpContext, error.StatusCode, error.Code, error.MessageKey);
        return new EmptyResult();
    }
}
