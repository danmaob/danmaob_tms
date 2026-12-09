using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Identity;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DanmaobTms.Api.Platform;

[Route(ApiRoutes.V1 + "/platform/auth")]
public sealed class PlatformAuthController : ControllerBase
{
    public const string InvalidCredentialsCode = "invalid_credentials";
    private readonly IPlatformSignIn _platformSignIn;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public PlatformAuthController(IPlatformSignIn platformSignIn, ProblemResponseWriter problemResponseWriter)
    {
        _platformSignIn = platformSignIn;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpPost("login")]
    [EnableRateLimiting(LoginRateLimit.PolicyName)]
    public async Task<IActionResult> LoginAsync([FromBody] LoginRequest? request, CancellationToken cancellationToken)
    {
        string email = request?.Email ?? string.Empty;
        string password = request?.Password ?? string.Empty;
        string? ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        PlatformSignInResult result = await _platformSignIn.SignInAsync(email, password, ipAddress, cancellationToken);
        IssuedAccessToken? accessToken = result.AccessToken;
        if (result.Status != PlatformSignInStatus.Succeeded)
        {
            return await ProblemAsync(StatusCodes.Status401Unauthorized, InvalidCredentialsCode, ErrorMessageKeys.InvalidCredentials);
        }
        if (accessToken is null)
        {
            return await ProblemAsync(StatusCodes.Status401Unauthorized, InvalidCredentialsCode, ErrorMessageKeys.InvalidCredentials);
        }
        return Ok(new AccessTokenResponse(accessToken.Token, accessToken.ExpiresAt));
    }

    [Authorize(AuthenticationSchemes = PlatformAuthentication.SchemeName)]
    [HttpGet("session")]
    public IActionResult GetSession()
    {
        string? platformAdminIdValue = User.FindFirst(ClaimsCurrentUser.UserIdClaimType)?.Value;
        if (Guid.TryParse(platformAdminIdValue, out Guid platformAdminId) == false)
        {
            return Unauthorized();
        }
        return Ok(new PlatformSessionResponse(platformAdminId));
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);
        return new EmptyResult();
    }
}
