using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DanmaobTms.Api.Identity;

[Route(ApiRoutes.V1 + "/auth/password-reset")]
public sealed class PasswordResetController : ControllerBase
{
    public const string InvalidResetTokenCode = "invalid_reset_token";
    public const string InvalidPasswordCode = "invalid_password";
    private readonly IPasswordReset _passwordReset;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public PasswordResetController(IPasswordReset passwordReset, ProblemResponseWriter problemResponseWriter)
    {
        _passwordReset = passwordReset;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpPost("request")]
    [EnableRateLimiting(LoginRateLimit.PolicyName)]
    public async Task<IActionResult> RequestAsync([FromBody] PasswordResetRequest? request, CancellationToken cancellationToken)
    {
        string email = request?.Email ?? string.Empty;
        string? ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        await _passwordReset.RequestAsync(email, ipAddress, cancellationToken);
        return Accepted();
    }

    [HttpPost("confirm")]
    [EnableRateLimiting(LoginRateLimit.PolicyName)]
    public async Task<IActionResult> ConfirmAsync([FromBody] PasswordResetConfirmation? request, CancellationToken cancellationToken)
    {
        string token = request?.Token ?? string.Empty;
        string newPassword = request?.NewPassword ?? string.Empty;
        string? ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        PasswordResetStatus status = await _passwordReset.ConfirmAsync(token, newPassword, ipAddress, cancellationToken);
        if (status == PasswordResetStatus.InvalidPassword)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidPasswordCode, ErrorMessageKeys.InvalidPassword);
        }
        if (status != PasswordResetStatus.Succeeded)
        {
            return await ProblemAsync(StatusCodes.Status400BadRequest, InvalidResetTokenCode, ErrorMessageKeys.InvalidResetToken);
        }
        return NoContent();
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);
        return new EmptyResult();
    }
}
