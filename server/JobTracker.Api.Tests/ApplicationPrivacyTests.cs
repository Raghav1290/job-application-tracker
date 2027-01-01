using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace JobTracker.Api.Tests;

public sealed class ApplicationPrivacyTests : IDisposable
{
    private readonly TestApp app = new();

    public void Dispose() => app.Dispose();

    private static async Task<int> CreateApplicationAsync(HttpClient client, object body)
    {
        var response = await client.PostAsJsonAsync("/api/applications", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
    }

    private static async Task<string[]> ListCompaniesAsync(HttpClient client)
    {
        var applications = await client.GetFromJsonAsync<JsonElement>("/api/applications");
        return [.. applications.EnumerateArray().Select(a => a.GetProperty("company").GetString()!)];
    }

    [Fact]
    public async Task Visitors_cannot_read_or_add_applications()
    {
        var visitor = app.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.GetAsync("/api/applications")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await visitor.GetAsync("/api/applications/1")).StatusCode);
        var create = await visitor.PostAsJsonAsync("/api/applications", new { Company = "Acme", Role = "Developer" });
        Assert.Equal(HttpStatusCode.Unauthorized, create.StatusCode);
    }

    [Fact]
    public async Task Each_user_lists_only_their_own_applications()
    {
        var ana = await app.SignUpAsync("ana@example.com");
        var ben = await app.SignUpAsync("ben@example.com");
        await CreateApplicationAsync(ana, new { Company = "Ana's company", Role = "Developer" });
        await CreateApplicationAsync(ben, new { Company = "Ben's company", Role = "Developer" });

        Assert.Equal(["Ana's company"], await ListCompaniesAsync(ana));
        Assert.Equal(["Ben's company"], await ListCompaniesAsync(ben));
    }

    [Fact]
    public async Task Another_users_application_looks_like_it_does_not_exist()
    {
        var ana = await app.SignUpAsync("ana@example.com");
        var ben = await app.SignUpAsync("ben@example.com");
        var id = await CreateApplicationAsync(ana, new { Company = "Acme", Role = "Developer" });

        Assert.Equal(HttpStatusCode.OK, (await ana.GetAsync($"/api/applications/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ben.GetAsync($"/api/applications/{id}")).StatusCode);
    }

    [Fact]
    public async Task A_client_cannot_choose_the_owner()
    {
        var ana = await app.SignUpAsync("ana@example.com");
        var ben = await app.SignUpAsync("ben@example.com");

        await CreateApplicationAsync(ben, new { Company = "Acme", Role = "Developer", UserId = "someone-else" });

        Assert.Equal(["Acme"], await ListCompaniesAsync(ben));
        Assert.Empty(await ListCompaniesAsync(ana));
    }
}
