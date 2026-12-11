using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Roles;
using DanmaobTms.Domain.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DanmaobTms.Api.Roles;

[Route(ApiRoutes.V1 + "/roles")]
public sealed class RolesController : ControllerBase
{
    public const string NotFoundCode = "not_found";
    public const string InvalidRoleNameCode = "invalid_role_name";
    public const string UnknownPermissionCode = "unknown_permission";
    public const string RoleNameTakenCode = "role_name_taken";
    public const string SystemRoleCode = "system_role";
    public const string RoleInUseCode = "role_in_use";

    private readonly IRoleManagement _roleManagement;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public RolesController(IRoleManagement roleManagement, ProblemResponseWriter problemResponseWriter)
    {
        _roleManagement = roleManagement;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpGet("permissions")]
    [RequirePermission(Permissions.RolesView)]
    public IActionResult GetPermissions()
    {
        return Ok(Permissions.All);
    }

    [HttpGet]
    [RequirePermission(Permissions.RolesView)]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<RoleSummary> roles = await _roleManagement.ListAsync(cancellationToken);
        return Ok(roles);
    }

    [HttpPost]
    [RequirePermission(Permissions.RolesManage)]
    public async Task<IActionResult> CreateAsync([FromBody] RoleRequest? request, CancellationToken cancellationToken)
    {
        string name = request?.Name ?? string.Empty;
        IReadOnlyList<string> permissions = request?.Permissions ?? Array.Empty<string>();
        RoleCommandResult result = await _roleManagement.CreateAsync(name, permissions, cancellationToken);
        if (result.Status != RoleCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }
        return StatusCode(StatusCodes.Status201Created, result.Role);
    }

    [HttpPut("{roleId:guid}")]
    [RequirePermission(Permissions.RolesManage)]
    public async Task<IActionResult> UpdateAsync(Guid roleId, [FromBody] RoleRequest? request, CancellationToken cancellationToken)
    {
        string name = request?.Name ?? string.Empty;
        IReadOnlyList<string> permissions = request?.Permissions ?? Array.Empty<string>();
        RoleCommandResult result = await _roleManagement.UpdateAsync(roleId, name, permissions, cancellationToken);
        if (result.Status != RoleCommandStatus.Succeeded)
        {
            return await FailureAsync(result.Status);
        }
        return Ok(result.Role);
    }

    [HttpDelete("{roleId:guid}")]
    [RequirePermission(Permissions.RolesManage)]
    public async Task<IActionResult> DeleteAsync(Guid roleId, CancellationToken cancellationToken)
    {
        RoleCommandStatus status = await _roleManagement.DeleteAsync(roleId, cancellationToken);
        if (status != RoleCommandStatus.Succeeded)
        {
            return await FailureAsync(status);
        }
        return NoContent();
    }

    private async Task<IActionResult> FailureAsync(RoleCommandStatus status)
    {
        if (status == RoleCommandStatus.NotFound)
        {
            return await ProblemAsync(StatusCodes.Status404NotFound, NotFoundCode, ErrorMessageKeys.NotFound);
        }
        if (status == RoleCommandStatus.InvalidName)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidRoleNameCode, ErrorMessageKeys.InvalidRoleName);
        }
        if (status == RoleCommandStatus.UnknownPermission)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, UnknownPermissionCode, ErrorMessageKeys.UnknownPermission);
        }
        if (status == RoleCommandStatus.NameTaken)
        {
            return await ProblemAsync(StatusCodes.Status409Conflict, RoleNameTakenCode, ErrorMessageKeys.RoleNameTaken);
        }
        if (status == RoleCommandStatus.SystemRole)
        {
            return await ProblemAsync(StatusCodes.Status409Conflict, SystemRoleCode, ErrorMessageKeys.SystemRole);
        }
        return await ProblemAsync(StatusCodes.Status409Conflict, RoleInUseCode, ErrorMessageKeys.RoleInUse);
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);
        return new EmptyResult();
    }
}
