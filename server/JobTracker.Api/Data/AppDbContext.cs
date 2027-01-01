using JobTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Store stage names rather than numbers, so reordering the enum can't corrupt data.
        modelBuilder.Entity<JobApplication>()
            .Property(application => application.Stage)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}
