using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Users;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Users;

[Route(ApiRoutes.V1 + "/users")]
public sealed class UsersController : ControllerBase
{
    public const string NotFoundCode = "not_found";
    public const string InvalidEmailCode = "invalid_email";
    public const string InvalidUserNameCode = "invalid_user_name";
    public const string UnknownRoleCode = "unknown_role";
    public const string EmailTakenCode = "email_taken";
    public const string SelfDeactivationCode = "self_deactivation";
    public const string LastAdministratorCode = "last_administrator";

    private readonly IUserManagement _userManagement;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public UsersController(IUserManagement userManagement, ProblemResponseWriter problemResponseWriter)
    {
        _userManagement = userManagement;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet]
    [RequirePermission(Permissions.UsersView)]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<UserSummary> users = await _userManagement.ListAsync(cancellationToken);
        return Ok(users);
    }

    [HttpPost]
    [RequirePermission(Permissions.UsersManage)]
    public async Task<IActionResult> CreateAsync([FromBody] UserCreateRequest? request, CancellationToken cancellationToken)
    {
        string email = request?.Email ?? string.Empty;
        string displayName = request?.DisplayName ?? string.Empty;
        IReadOnlyList<Guid> roleIds = request?.RoleIds ?? Array.Empty<Guid>();
        string? ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        UserCommandResult result = await _userManagement.CreateAsync(email, displayName, roleIds, ipAddress, cancellationToken);
        if (result.Status != UserCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }
        return StatusCode(StatusCodes.Status201Created, result.User);
    }

    [HttpPut("{userId:guid}")]
    [RequirePermission(Permissions.UsersManage)]
    public async Task<IActionResult> UpdateAsync(Guid userId, [FromBody] UserUpdateRequest? request, CancellationToken cancellationToken)
    {
        string displayName = request?.DisplayName ?? string.Empty;
        IReadOnlyList<Guid> roleIds = request?.RoleIds ?? Array.Empty<Guid>();
        UserCommandResult result = await _userManagement.UpdateAsync(userId, displayName, roleIds, cancellationToken);
        if (result.Status != UserCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }
        return Ok(result.User);
    }

    [HttpPost("{userId:guid}/deactivate")]
    [RequirePermission(Permissions.UsersManage)]
    public async Task<IActionResult> DeactivateAsync(Guid userId, CancellationToken cancellationToken)
    {
        UserCommandStatus status = await _userManagement.DeactivateAsync(userId, cancellationToken);
        if (status != UserCommandStatus.Succeeded)
        {
            return await FailureAsync(status);
        }
        return NoContent();
    }

    [HttpPost("{userId:guid}/reactivate")]
    [RequirePermission(Permissions.UsersManage)]
    public async Task<IActionResult> ReactivateAsync(Guid userId, CancellationToken cancellationToken)
    {
        UserCommandStatus status = await _userManagement.ReactivateAsync(userId, cancellationToken);
        if (status != UserCommandStatus.Succeeded)
        {
            return await FailureAsync(status);
        }
        return NoContent();
    }

    private async Task<IActionResult> FailureAsync(UserCommandStatus status)
    {
        if (status == UserCommandStatus.NotFound)
        {
            return await ProblemAsync(StatusCodes.Status404NotFound, NotFoundCode, ErrorMessageKeys.NotFound);
        }
        if (status == UserCommandStatus.InvalidEmail)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidEmailCode, ErrorMessageKeys.InvalidEmail);
        }
        if (status == UserCommandStatus.InvalidName)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidUserNameCode, ErrorMessageKeys.InvalidUserName);
        }
        if (status == UserCommandStatus.UnknownRole)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, UnknownRoleCode, ErrorMessageKeys.UnknownRole);
        }
        if (status == UserCommandStatus.EmailTaken)
        {
            return await ProblemAsync(StatusCodes.Status409Conflict, EmailTakenCode, ErrorMessageKeys.EmailTaken);
        }
        if (status == UserCommandStatus.SelfDeactivation)
        {
            return await ProblemAsync(StatusCodes.Status409Conflict, SelfDeactivationCode, ErrorMessageKeys.SelfDeactivation);
        }
        return await ProblemAsync(StatusCodes.Status409Conflict, LastAdministratorCode, ErrorMessageKeys.LastAdministrator);
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);
        return new EmptyResult();
    }
}
