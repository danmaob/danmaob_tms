using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Routing;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<DatabaseOptions>().Configure<IConfiguration>((options, configuration) => options.ConnectionString = configuration.GetConnectionString("DanmaobTms") ?? string.Empty).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<DatabaseOptions>, DatabaseOptionsValidator>();
builder.Services.AddLocalization();
builder.Services.AddSingleton<IStringLocalizer>(serviceProvider => serviceProvider.GetRequiredService<IStringLocalizerFactory>().Create(typeof(ApiRoutes)));
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = ProblemDetailsCustomization.Apply);
builder.Services.AddHealthChecks();

WebApplication app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapHealthChecks("/" + ApiRoutes.V1 + "/health");

app.Run();

public partial class Program
{
}
