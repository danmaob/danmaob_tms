using System;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Tenancy;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DanmaobTms.Api.Identity;

[Route(ApiRoutes.V1 + "/auth")]
public sealed class AuthController : ControllerBase
{
    public const string InvalidCredentialsCode = "invalid_credentials";
    public const string CompanySelectionRequiredCode = "company_selection_required";
    private readonly IPasswordSignIn _passwordSignIn;
    private readonly ISessionRenewal _sessionRenewal;
    private readonly ICurrentUser _currentUser;
    private readonly ICurrentTenant _currentTenant;
    private readonly ProblemResponseWriter _problemResponseWriter;

    public AuthController(IPasswordSignIn passwordSignIn, ISessionRenewal sessionRenewal, ICurrentUser currentUser, ICurrentTenant currentTenant, ProblemResponseWriter problemResponseWriter)
    {
        _passwordSignIn = passwordSignIn;
        _sessionRenewal = sessionRenewal;
        _currentUser = currentUser;
        _currentTenant = currentTenant;
        _problemResponseWriter = problemResponseWriter;
    }

    [HttpPost("login")]
    [EnableRateLimiting(LoginRateLimit.PolicyName)]
    public async Task<IActionResult> LoginAsync([FromBody] LoginRequest? request, CancellationToken cancellationToken)
    {
        string email = request?.Email ?? string.Empty;
        string password = request?.Password ?? string.Empty;
        string? ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        PasswordSignInResult result = await _passwordSignIn.SignInAsync(email, password, ipAddress, cancellationToken);
        SessionTokens? tokens = result.Tokens;
        if (result.Status == PasswordSignInStatus.CompanySelectionRequired)
        {
            return await ProblemAsync(StatusCodes.Status409Conflict, CompanySelectionRequiredCode, ErrorMessageKeys.CompanySelectionRequired);
        }
        if (result.Status != PasswordSignInStatus.Succeeded)
        {
            return await ProblemAsync(StatusCodes.Status401Unauthorized, InvalidCredentialsCode, ErrorMessageKeys.InvalidCredentials);
        }
        if (tokens is null)
        {
            return await ProblemAsync(StatusCodes.Status401Unauthorized, InvalidCredentialsCode, ErrorMessageKeys.InvalidCredentials);
        }
        RefreshTokenCookie.Append(Response, tokens.RefreshToken, tokens.RefreshTokenExpiresAt);
        return Ok(new AccessTokenResponse(tokens.AccessToken, tokens.AccessTokenExpiresAt));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshAsync(CancellationToken cancellationToken)
    {
        string? refreshToken = RefreshTokenCookie.Read(Request);
        if (refreshToken is null)
        {
            return Unauthorized();
        }
        string? ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        SessionTokens? tokens = await _sessionRenewal.RefreshAsync(refreshToken, ipAddress, cancellationToken);
        if (tokens is null)
        {
            RefreshTokenCookie.Delete(Response);
            return Unauthorized();
        }
        RefreshTokenCookie.Append(Response, tokens.RefreshToken, tokens.RefreshTokenExpiresAt);
        return Ok(new AccessTokenResponse(tokens.AccessToken, tokens.AccessTokenExpiresAt));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken)
    {
        string? refreshToken = RefreshTokenCookie.Read(Request);
        string? ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        if (refreshToken is not null)
        {
            await _sessionRenewal.SignOutAsync(refreshToken, ipAddress, cancellationToken);
        }
        RefreshTokenCookie.Delete(Response);
        return NoContent();
    }

    [Authorize]
    [HttpGet("session")]
    public IActionResult GetSession()
    {
        Guid? userId = _currentUser.UserId;
        if (userId is null)
        {
            return Unauthorized();
        }
        Guid tenantId = _currentTenant.TenantId;
        return Ok(new SessionResponse(userId.Value, tenantId));
    }

    private async Task<IActionResult> ProblemAsync(int statusCode, string code, string messageKey)
    {
        await _problemResponseWriter.WriteAsync(HttpContext, statusCode, code, messageKey);
        return new EmptyResult();
    }
}
