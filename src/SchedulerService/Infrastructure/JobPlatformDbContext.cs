using Microsoft.EntityFrameworkCore;
using SchedulerService.Infrastructure.Data.Entities;

namespace SchedulerService.Infrastructure.Data;

public class JobPlatformDbContext(DbContextOptions<JobPlatformDbContext> options) : DbContext(options)
{
    public DbSet<Job> Jobs { get; set; }

    public DbSet<Agent> Agents { get; set; }

    public DbSet<JobLog> JobLogs { get; set; }

    public DbSet<JobRelation> JobRelations { get; set; }

    public DbSet<JobSchedule> JobSchedules { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(j => j.Id);
            entity.HasMany(j => j.JobLog).WithOne(jl => jl.Job).HasForeignKey(jl => jl.JobId);

        });
        modelBuilder.Entity<Agent>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasMany(a => a.Jobs).WithOne(j => j.Agent).HasForeignKey(j => j.AgentId);
        });
        modelBuilder.Entity<JobRelation>(entity =>
        {
            entity.HasKey(r => new { r.ParentId, r.ChildId });

            entity.HasOne(r => r.Parent)
            .WithMany()
            .HasForeignKey(r => r.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Child)
                .WithMany()
                .HasForeignKey(r => r.ChildId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<JobLog>().HasKey(j => j.Id);
        modelBuilder.Entity<JobSchedule>().HasKey(j => j.Id);
    }
}