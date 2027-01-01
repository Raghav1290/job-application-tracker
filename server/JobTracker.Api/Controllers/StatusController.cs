using System.Data.Common;
using JobTracker.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Controllers;

public record StatusResponse(bool DatabaseConnected);

[AllowAnonymous]
[ApiController]
[Route("api/[controller]")]
public class StatusController(AppDbContext db, ILogger<StatusController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StatusResponse>> Get(CancellationToken cancellationToken)
    {
        try
        {
            await db.JobApplications.AnyAsync(cancellationToken);
            return new StatusResponse(true);
        }
        catch (DbException exception)
        {
            // Details go to the server log only; the response must not expose them.
            logger.LogError(exception, "Could not read from the database");
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new StatusResponse(false));
        }
    }
}
