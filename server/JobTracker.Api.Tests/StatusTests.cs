using System.Net;
using System.Net.Http.Json;
using JobTracker.Api.Controllers;
using JobTracker.Api.Data;
using JobTracker.Api.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace JobTracker.Api.Tests;

public class StatusTests
{
    // SQLite keeps these tests independent of a local MySQL server.
    private static WebApplicationFactory<Program> CreateApp(SqliteConnection connection) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
                services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));
            });
        });

    [Fact]
    public async Task Returns_the_number_of_saved_applications()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var app = CreateApp(connection);
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.EnsureCreatedAsync();
            db.JobApplications.Add(new JobApplication { Company = "Example Ltd", Role = "Developer" });
            await db.SaveChangesAsync();
        }

        var status = await app.CreateClient().GetFromJsonAsync<StatusResponse>("/api/status");

        Assert.Equal(new StatusResponse(true, 1), status);
    }

    [Fact]
    public async Task Returns_503_without_details_when_the_database_is_unavailable()
    {
        await using var connection = new SqliteConnection("Data Source=missing-file.db;Mode=ReadOnly");
        await using var app = CreateApp(connection);

        var response = await app.CreateClient().GetAsync("/api/status");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(new StatusResponse(false, null), await response.Content.ReadFromJsonAsync<StatusResponse>());
    }
}
