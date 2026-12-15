using System;
using DanmaobTms.Api.Authorization;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Identity;
using DanmaobTms.Api.Localization;
using DanmaobTms.Api.Platform;
using DanmaobTms.Api.Routing;
using DanmaobTms.Api.Tenancy;
using DanmaobTms.Application.Auditing;
using DanmaobTms.Application.Authorization;
using DanmaobTms.Application.Branches;
using DanmaobTms.Application.Companies;
using DanmaobTms.Application.Email;
using DanmaobTms.Application.Files;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using DanmaobTms.Application.Roles;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Application.Users;
using DanmaobTms.Infrastructure.Auditing;
using DanmaobTms.Infrastructure.Authorization;
using DanmaobTms.Infrastructure.Branches;
using DanmaobTms.Infrastructure.Companies;
using DanmaobTms.Infrastructure.Email;
using DanmaobTms.Infrastructure.Files;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Localization;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using DanmaobTms.Infrastructure.Roles;
using DanmaobTms.Infrastructure.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<DatabaseOptions>().Configure<IConfiguration>((options, configuration) => options.ConnectionString = configuration.GetConnectionString("DanmaobTms") ?? string.Empty).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<DatabaseOptions>, DatabaseOptionsValidator>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentTenant, ClaimsCurrentTenant>();
builder.Services.AddScoped<ICurrentUser, ClaimsCurrentUser>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddDbContext<TmsDbContext>((provider, options) => options.UseSqlServer(provider.GetRequiredService<IOptions<DatabaseOptions>>().Value.ConnectionString));
builder.Services.AddOptions<MessageLocalizationOptions>().BindConfiguration(MessageLocalizationOptions.SectionName).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<MessageLocalizationOptions>, MessageLocalizationOptionsValidator>();
builder.Services.AddOptions<RequestLocalizationOptions>().Configure<IOptions<MessageLocalizationOptions>>((options, messages) => RequestCultures.Apply(options, messages.Value));
builder.Services.AddOptions<CrossOriginOptions>().BindConfiguration(CrossOriginOptions.SectionName).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<CrossOriginOptions>, CrossOriginOptionsValidator>();
builder.Services.AddCors();
builder.Services.AddOptions<CorsOptions>().Configure<IOptions<CrossOriginOptions>>((options, crossOrigin) => CrossOriginPolicy.Apply(options, crossOrigin.Value));
builder.Services.AddOptions<LocalFileStorageOptions>().BindConfiguration(LocalFileStorageOptions.SectionName).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<LocalFileStorageOptions>, LocalFileStorageOptionsValidator>();
builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();
builder.Services.AddOptions<LocalEmailOptions>().BindConfiguration(LocalEmailOptions.SectionName).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<LocalEmailOptions>, LocalEmailOptionsValidator>();
builder.Services.AddSingleton<IEmailSender, LocalEmailSender>();
builder.Services.AddSingleton<JsonMessageDictionary>();
builder.Services.AddSingleton<IStringLocalizer, JsonStringLocalizer>();
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = ProblemDetailsCustomization.Apply);
builder.Services.AddExceptionHandler<TenantNotResolvedExceptionHandler>();
builder.Services.AddExceptionHandler<ForeignTenantWriteExceptionHandler>();
builder.Services.AddHealthChecks();
builder.Services.AddOptions<SessionTokenOptions>().BindConfiguration(SessionTokenOptions.SectionName).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<SessionTokenOptions>, SessionTokenOptionsValidator>();
builder.Services.AddSingleton<SessionPolicy>(provider => SessionPolicyFactory.Create(provider.GetRequiredService<IOptions<SessionTokenOptions>>().Value));
builder.Services.AddSingleton<IUserPasswordHasher, UserPasswordHasher>();
builder.Services.AddSingleton<IRefreshTokenSecrets, RandomRefreshTokenSecrets>();
builder.Services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();
builder.Services.AddScoped<ISessionStatus, SessionStatus>();
builder.Services.AddScoped<IPasswordSignIn, PasswordSignIn>();
builder.Services.AddScoped<ISessionRenewal, SessionRenewal>();
builder.Services.AddSingleton<ProblemResponseWriter>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer().AddJwtBearer(PlatformAuthentication.SchemeName);
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<IOptions<SessionTokenOptions>>((options, sessionTokens) => AccessTokenValidation.Apply(options, sessionTokens.Value));
builder.Services.AddOptions<JwtBearerOptions>(PlatformAuthentication.SchemeName).Configure<IOptions<SessionTokenOptions>, IOptions<PlatformTokenOptions>>((options, sessionTokens, platformTokens) => PlatformAccessTokenValidation.Apply(options, sessionTokens.Value, platformTokens.Value));
builder.Services.AddAuthorization();
builder.Services.AddScoped<IUserPermissions, UserPermissions>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddScoped<IRoleManagement, RoleManagement>();
builder.Services.AddScoped<ICompanyManagement, CompanyManagement>();
builder.Services.AddScoped<IBranchManagement, BranchManagement>();
builder.Services.AddScoped<IUserManagement, UserManagement>();
builder.Services.AddScoped<ICompanyAuditLog, CompanyAuditLog>();
builder.Services.AddScoped<ICompanySecurityLog, CompanySecurityLog>();
builder.Services.AddOptions<LoginRateLimitOptions>().BindConfiguration(LoginRateLimitOptions.SectionName).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<LoginRateLimitOptions>, LoginRateLimitOptionsValidator>();
builder.Services.AddRateLimiter(options => options.RejectionStatusCode = StatusCodes.Status429TooManyRequests);
builder.Services.AddOptions<RateLimiterOptions>().Configure<IOptions<LoginRateLimitOptions>>((options, loginRateLimit) => LoginRateLimit.Apply(options, loginRateLimit.Value));
builder.Services.AddOptions<PasswordResetOptions>().BindConfiguration(PasswordResetOptions.SectionName).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<PasswordResetOptions>, PasswordResetOptionsValidator>();
builder.Services.AddSingleton<PasswordResetPolicy>(provider => PasswordResetPolicyFactory.Create(provider.GetRequiredService<IOptions<PasswordResetOptions>>().Value));
builder.Services.AddScoped<IPasswordReset, PasswordReset>();
builder.Services.AddOptions<PlatformTokenOptions>().BindConfiguration(PlatformTokenOptions.SectionName).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<PlatformTokenOptions>, PlatformTokenOptionsValidator>();
builder.Services.AddSingleton<PlatformSignInPolicy>(provider => PlatformSignInPolicyFactory.Create(provider.GetRequiredService<IOptions<SessionTokenOptions>>().Value));
builder.Services.AddSingleton<IPlatformAdminPasswordHasher, PlatformAdminPasswordHasher>();
builder.Services.AddSingleton<IPlatformAccessTokenIssuer, JwtPlatformAccessTokenIssuer>();
builder.Services.AddScoped<IPlatformSessionStatus, PlatformSessionStatus>();
builder.Services.AddScoped<IPlatformSignIn, PlatformSignIn>();
builder.Services.AddScoped<IPlatformAdminSetup, PlatformAdminSetup>();
builder.Services.AddScoped<ICompanyOnboarding, CompanyOnboarding>();
builder.Services.AddScoped<IPlatformAuditLog, PlatformAuditLog>();
builder.Services.AddSingleton<IAuthorizationHandler, PlatformPermissionAuthorizationHandler>();
builder.Services.AddControllers();

WebApplication app = builder.Build();

if (PlatformAdminSetupCommand.IsRequested(args))
{
    Environment.ExitCode = await PlatformAdminSetupCommand.RunAsync(app.Services, Console.In, Console.Out);
    return;
}

app.UseRequestLocalization();
app.UseCors();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/" + ApiRoutes.V1 + "/health");
app.MapControllers();

app.Run();

public partial class Program
{
}
