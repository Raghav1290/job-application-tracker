using System.Net;
using System.Net.Http.Json;
using JobTracker.Api.Controllers;

namespace JobTracker.Api.Tests;

public sealed class AuthTests : IDisposable
{
    private const string Email = "ana@example.com";
    private readonly TestApp app = new();

    public void Dispose() => app.Dispose();

    private static Task<HttpResponseMessage> LogInAsync(HttpClient client, string email, string password) =>
        client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));

    [Fact]
    public async Task Signing_up_logs_the_user_in()
    {
        var client = await app.SignUpAsync(Email);

        Assert.Equal(new UserResponse(Email), await client.GetFromJsonAsync<UserResponse>("/api/auth/me"));
    }

    [Fact]
    public async Task Login_cookie_is_hidden_from_scripts_and_other_sites()
    {
        var response = await app.CreateClient()
            .PostAsJsonAsync("/api/auth/register", new RegisterRequest(Email, TestApp.Password));

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("jobtracker="));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task An_email_can_only_be_registered_once()
    {
        await app.SignUpAsync(Email);

        var response = await app.CreateClient()
            .PostAsJsonAsync("/api/auth/register", new RegisterRequest(Email.ToUpperInvariant(), TestApp.Password));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData("not-an-email", TestApp.Password)]
    [InlineData(Email, "short")]
    public async Task Invalid_sign_up_details_are_rejected(string email, string password)
    {
        var response = await app.CreateClient()
            .PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, password));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Logging_out_ends_access_and_logging_in_restores_it()
    {
        var client = await app.SignUpAsync(Email);

        await client.PostAsync("/api/auth/logout", null);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/auth/me")).StatusCode);

        (await LogInAsync(client, Email, TestApp.Password)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/auth/me")).StatusCode);
    }

    [Theory]
    [InlineData(Email)]
    [InlineData("nobody@example.com")]
    public async Task Failed_logins_look_the_same_whether_or_not_the_account_exists(string email)
    {
        await app.SignUpAsync(Email);

        var response = await LogInAsync(app.CreateClient(), email, "wrong-password");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("Email or password is incorrect.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Five_wrong_passwords_lock_the_account()
    {
        await app.SignUpAsync(Email);
        var client = app.CreateClient();
        for (var attempt = 0; attempt < 5; attempt++)
        {
            await LogInAsync(client, Email, "wrong-password");
        }

        var response = await LogInAsync(client, Email, TestApp.Password);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
