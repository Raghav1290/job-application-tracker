using System.ComponentModel.DataAnnotations;

namespace JobTracker.Api.Models;

public enum ApplicationStage
{
    Saved,
    Applied,
    Interview,
    Offer,
    Rejected
}

public class JobApplication
{
    public int Id { get; set; }

    public required string UserId { get; set; }

    [MaxLength(200)]
    public required string Company { get; set; }

    [MaxLength(200)]
    public required string Role { get; set; }

    [MaxLength(2000)]
    public string? JobUrl { get; set; }

    public ApplicationStage Stage { get; set; } = ApplicationStage.Saved;

    public DateOnly? AppliedOn { get; set; }

    [MaxLength(4000)]
    public string? Notes { get; set; }
}
