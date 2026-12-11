using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DanmaobTms.Api.Identity;
using DanmaobTms.Api.Tenancy;
using DanmaobTms.Application.Identity;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Tests.Identity;
using DanmaobTms.Tests.Roles;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DanmaobTms.Tests.Api;

public static class RoleEndpoints
{
    public const string SigningKey = "danmaob-tms-test-signing-key-0123456789";

    public static WebApplicationFactory<Program> CreateFactory(ApiFactory baseFactory, DbContextOptions<TmsDbContext> options)
    {
        return baseFactory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => Register(services, options)));
    }

    public static async Task<TenantMembership> SeedUserWithRoleAsync(DbContextOptions<TmsDbContext> options, string roleName, bool isSystem, IReadOnlyList<string> permissions)
    {
        TenantMembership membership = await SessionDatabase.SeedUserAsync(options);
        Role role = await RoleDatabase.SeedRoleAsync(options, membership.TenantId, roleName, isSystem, permissions);
        await RoleDatabase.AssignAsync(options, membership, role);
        return membership;
    }

    public static string IssueToken(WebApplicationFactory<Program> factory, TenantMembership membership)
    {
        IAccessTokenIssuer issuer = factory.Services.GetRequiredService<IAccessTokenIssuer>();
        IssuedAccessToken issued = issuer.Issue(membership.UserId, membership.CustomerAccountId, membership.TenantId);
        return issued.Token;
    }

    public static string IssueTokenWithEmptyCompany(TenantMembership membership)
    {
        Dictionary<string, object> claims = new Dictionary<string, object>();
        claims.Add(ClaimsCurrentUser.UserIdClaimType, membership.UserId.ToString());
        claims.Add(JwtAccessTokenIssuer.CustomerAccountIdClaimType, membership.CustomerAccountId.ToString());
        claims.Add(ClaimsCurrentTenant.TenantIdClaimType, Guid.Empty.ToString());
        SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor();
        descriptor.Issuer = "danmaob-tms";
        descriptor.Audience = "danmaob-tms-web";
        descriptor.Expires = TimeProvider.System.GetUtcNow().AddMinutes(5).UtcDateTime;
        descriptor.Claims = claims;
        descriptor.SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)), SecurityAlgorithms.HmacSha256);
        JsonWebTokenHandler handler = new JsonWebTokenHandler();
        return handler.CreateToken(descriptor);
    }

    private static void Register(IServiceCollection services, DbContextOptions<TmsDbContext> options)
    {
        services.RemoveAll<DbContextOptions<TmsDbContext>>();
        services.AddSingleton<DbContextOptions<TmsDbContext>>(options);
        services.AddSingleton<ISessionStatus>(new FakeSessionStatus(true));
    }
}
