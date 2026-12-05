using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DanmaobTms.Tests.Api;

public sealed class AuthLogoutTests
{
    [Fact]
    public async Task Logout_WithACookie_SignsOutAndDeletesTheCookie()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/logout");
        request.Headers.Add("Cookie", "tms_refresh=refresh-1");
        using HttpResponseMessage response = await client.SendAsync(request);
        string setCookie = string.Join(";", response.Headers.GetValues("Set-Cookie"));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.StartsWith("tms_refresh=;", setCookie);
        Assert.Equal("refresh-1", sessionRenewal.SignedOutToken);
        Assert.Equal(1, sessionRenewal.SignOutCount);
    }

    [Fact]
    public async Task Logout_WithoutCookie_DeletesTheCookieWithoutSigningOut()
    {
        FakePasswordSignIn passwordSignIn = new FakePasswordSignIn(new PasswordSignInResult(PasswordSignInStatus.InvalidCredentials, null));
        FakeSessionRenewal sessionRenewal = new FakeSessionRenewal(null);
        FakeSessionStatus sessionStatus = new FakeSessionStatus(true);
        using ApiFactory baseFactory = new ApiFactory();
        using WebApplicationFactory<Program> factory = AuthFakes.CreateFactory(baseFactory, passwordSignIn, sessionRenewal, sessionStatus);
        using HttpClient client = AuthFakes.CreateClient(factory);
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/logout");
        using HttpResponseMessage response = await client.SendAsync(request);
        string setCookie = string.Join(";", response.Headers.GetValues("Set-Cookie"));
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.StartsWith("tms_refresh=;", setCookie);
        Assert.Equal(0, sessionRenewal.SignOutCount);
    }
}
