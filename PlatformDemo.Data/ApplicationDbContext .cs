using Microsoft.EntityFrameworkCore;
using PlatformDemo.Data.Entities;

namespace PlatformDemo.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ServicePlan> ServicePlans { get; set; }
    public DbSet<Timesheet> Timesheets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure one-to-many relationship
        modelBuilder.Entity<Timesheet>()
            .HasOne(t => t.ServicePlan)
            .WithMany(sp => sp.Timesheets)
            .HasForeignKey(t => t.ServicePlanId)
            .OnDelete(DeleteBehavior.Cascade); // optional: delete timesheets if service plan is deleted
    }
}
