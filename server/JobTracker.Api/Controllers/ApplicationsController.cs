using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Security.Claims;
using JobTracker.Api.Data;
using JobTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Controllers;

public record CreateApplicationRequest(
    [Required, MaxLength(200)] string Company,
    [Required, MaxLength(200)] string Role);

public record ApplicationResponse(int Id, string Company, string Role, ApplicationStage Stage);

[ApiController]
[Route("api/[controller]")]
public class ApplicationsController(AppDbContext db) : ControllerBase
{
    private static readonly Expression<Func<JobApplication, ApplicationResponse>> ToResponse =
        a => new ApplicationResponse(a.Id, a.Company, a.Role, a.Stage);

    // The owner always comes from the login cookie, never from anything the client sends.
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Every query starts here, so no action can reach another user's data.
    private IQueryable<JobApplication> OwnApplications
    {
        get
        {
            var userId = UserId;
            return db.JobApplications.Where(a => a.UserId == userId);
        }
    }

    [HttpGet]
    public Task<List<ApplicationResponse>> List(CancellationToken cancellationToken) =>
        OwnApplications.OrderByDescending(a => a.Id).Select(ToResponse).ToListAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApplicationResponse>> Get(int id, CancellationToken cancellationToken)
    {
        var application = await OwnApplications
            .Where(a => a.Id == id)
            .Select(ToResponse)
            .SingleOrDefaultAsync(cancellationToken);

        // 404 rather than 403, so users can't discover which IDs exist.
        return application is null ? NotFound() : application;
    }

    [HttpPost]
    public async Task<ActionResult<ApplicationResponse>> Create(
        CreateApplicationRequest request, CancellationToken cancellationToken)
    {
        var application = new JobApplication
        {
            UserId = UserId,
            Company = request.Company,
            Role = request.Role
        };
        db.JobApplications.Add(application);
        await db.SaveChangesAsync(cancellationToken);

        var response = new ApplicationResponse(
            application.Id, application.Company, application.Role, application.Stage);
        return CreatedAtAction(nameof(Get), new { id = application.Id }, response);
    }
}
