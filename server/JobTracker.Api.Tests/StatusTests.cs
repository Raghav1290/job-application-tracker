using System.Net;
using System.Net.Http.Json;
using JobTracker.Api.Controllers;

namespace JobTracker.Api.Tests;

public class StatusTests
{
    [Fact]
    public async Task Reports_a_working_database_without_login()
    {
        using var app = new TestApp();

        var status = await app.CreateClient().GetFromJsonAsync<StatusResponse>("/api/status");

        Assert.Equal(new StatusResponse(true), status);
    }

    [Fact]
    public async Task Returns_503_without_details_when_the_database_is_unavailable()
    {
        using var app = new TestApp("Data Source=missing-file.db;Mode=ReadOnly", createDatabase: false);

        var response = await app.CreateClient().GetAsync("/api/status");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("""{"databaseConnected":false}""", await response.Content.ReadAsStringAsync());
    }
}
