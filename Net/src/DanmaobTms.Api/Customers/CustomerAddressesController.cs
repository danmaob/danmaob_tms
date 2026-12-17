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

[Route(ApiRoutes.V1 + "/customers/{customerId:guid}/addresses")]
public sealed class CustomerAddressesController : ControllerBase
{
    private readonly ICustomerAddresses _customerAddresses;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public CustomerAddressesController(ICustomerAddresses customerAddresses, ProblemResponseWriter problemResponseWriter)
    {
        _customerAddresses = customerAddresses;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.CustomersView)]
    public async Task<IActionResult> ListAsync(Guid customerId, CancellationToken cancellationToken)
    {
        IReadOnlyList<AddressSummary>? addresses = await _customerAddresses.ListAsync(customerId, cancellationToken);

        if (addresses is null)
        {
            return await FailureAsync(CustomerCommandStatus.NotFound);
        }

        return Ok(addresses);
    }

    [HttpPost]
    [RequirePermission(Permissions.CustomersManage)]
    public async Task<IActionResult> CreateAsync(Guid customerId, [FromBody] AddressRequest? request, CancellationToken cancellationToken)
    {
        AddressCommandResult result = await _customerAddresses.CreateAsync(customerId, ToInput(request), cancellationToken);

        if (result.Status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return StatusCode(StatusCodes.Status201Created, result.Address);
    }

    [HttpPut("{addressId:guid}")]
    [RequirePermission(Permissions.CustomersManage)]
    public async Task<IActionResult> UpdateAsync(Guid customerId, Guid addressId, [FromBody] AddressRequest? request, CancellationToken cancellationToken)
    {
        AddressCommandResult result = await _customerAddresses.UpdateAsync(customerId, addressId, ToInput(request), cancellationToken);

        if (result.Status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }

        return Ok(result.Address);
    }

    [HttpDelete("{addressId:guid}")]
    [RequirePermission(Permissions.CustomersManage)]
    public async Task<IActionResult> DeactivateAsync(Guid customerId, Guid addressId, CancellationToken cancellationToken)
    {
        CustomerCommandStatus status = await _customerAddresses.DeactivateAsync(customerId, addressId, cancellationToken);

        if (status != CustomerCommandStatus.Succeeded)
        {
            return await FailureAsync(status);
        }

        return NoContent();
    }

    private static AddressInput ToInput(AddressRequest? request)
    {
        return new AddressInput(request?.Name ?? string.Empty, request?.PostalCode ?? string.Empty, request?.Street, request?.ExteriorNumber, request?.InteriorNumber, request?.Neighborhood, request?.Municipality, request?.State);
    }

    private async Task<IActionResult> FailureAsync(CustomerCommandStatus status)
    {
        CustomerError error = CustomerErrors.Describe(status);
        await _problemResponseWriter.WriteAsync(HttpContext, error.StatusCode, error.Code, error.MessageKey);
        return new EmptyResult();
    }
}
