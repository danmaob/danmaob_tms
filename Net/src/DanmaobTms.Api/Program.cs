using System;
using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Identity;
using DanmaobTms.Api.Localization;
using DanmaobTms.Api.Routing;
using DanmaobTms.Api.Tenancy;
using DanmaobTms.Application.Email;
using DanmaobTms.Application.Files;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Infrastructure.Email;
using DanmaobTms.Infrastructure.Files;
using DanmaobTms.Infrastructure.Localization;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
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
builder.Services.AddHealthChecks();

WebApplication app = builder.Build();

app.UseRequestLocalization();
app.UseCors();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapHealthChecks("/" + ApiRoutes.V1 + "/health");

app.Run();

public partial class Program
{
}
