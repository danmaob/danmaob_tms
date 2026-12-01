using Microsoft.AspNetCore.Cors.Infrastructure;

namespace DanmaobTms.Api.Configuration;

public static class CrossOriginPolicy
{
    public static void Apply(CorsOptions options, CrossOriginOptions crossOrigin)
    {
        options.AddDefaultPolicy(policy => policy.WithOrigins(crossOrigin.AllowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials());
    }
}
