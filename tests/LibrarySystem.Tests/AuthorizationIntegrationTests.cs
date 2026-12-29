using System.Net;
using Xunit;

namespace LibrarySystem.Tests;

public class AuthorizationIntegrationTests
{
    [Fact]
    public async Task Visitor_AccessingBooks_RedirectsToLogin()
    {
        using var factory = new AuthorizationTestFactory();

        using var client = factory.CreateClient(
            new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        var response = await client.GetAsync("/Books");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        Assert.Contains(
            "/Account/Login",
            response.Headers.Location?.ToString());
    }
    [Fact]
    public async Task Borrower_AccessingUsers_IsForbidden()
    {
        using var factory = new AuthorizationTestFactory(
            useFakeAuthentication: true);

        using var client = factory.CreateClient(
            new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        client.DefaultRequestHeaders.Add(
            "X-Test-Role", "Borrower");

        var response = await client.GetAsync("/Users");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }
}