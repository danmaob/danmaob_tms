using DanmaobTms.Api.Configuration;
using DanmaobTms.Api.Errors;
using DanmaobTms.Api.Localization;
using DanmaobTms.Api.Routing;
using DanmaobTms.Infrastructure.Localization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<DatabaseOptions>().Configure<IConfiguration>((options, configuration) => options.ConnectionString = configuration.GetConnectionString("DanmaobTms") ?? string.Empty).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<DatabaseOptions>, DatabaseOptionsValidator>();
builder.Services.AddOptions<MessageLocalizationOptions>().BindConfiguration(MessageLocalizationOptions.SectionName).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<MessageLocalizationOptions>, MessageLocalizationOptionsValidator>();
builder.Services.AddOptions<RequestLocalizationOptions>().Configure<IOptions<MessageLocalizationOptions>>((options, messages) => RequestCultures.Apply(options, messages.Value));
builder.Services.AddSingleton<JsonMessageDictionary>();
builder.Services.AddSingleton<IStringLocalizer, JsonStringLocalizer>();
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = ProblemDetailsCustomization.Apply);
builder.Services.AddHealthChecks();

WebApplication app = builder.Build();

app.UseRequestLocalization();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapHealthChecks("/" + ApiRoutes.V1 + "/health");

app.Run();

public partial class Program
{
}
