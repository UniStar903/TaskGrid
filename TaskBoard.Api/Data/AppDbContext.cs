using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Models;
using TaskModel = TaskBoard.Api.Models.Task;

namespace TaskBoard.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<TaskModel> Tasks { get; set; } = null!;
    public DbSet<Comment> Comments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships and cascade deletes
        modelBuilder.Entity<Project>()
            .HasMany(p => p.Tasks)
            .WithOne(t => t.Project)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TaskModel>()
            .HasMany(t => t.Comments)
            .WithOne(c => c.Task)
            .HasForeignKey(c => c.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        // Unique constraint on Project.Name
        modelBuilder.Entity<Project>()
            .HasIndex(p => p.Name)
            .IsUnique();

        // Seed data
        SeedData.Seed(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Auto-set timestamps
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is TaskModel && (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var task = (TaskModel)entry.Entity;
            if (entry.State == EntityState.Added)
            {
                task.CreatedAt = DateTime.UtcNow;
            }
            task.UpdatedAt = DateTime.UtcNow;
        }

        // Auto-set CreatedAt for Projects and Comments
        var projectEntries = ChangeTracker.Entries()
            .Where(e => e.Entity is Project && e.State == EntityState.Added);

        foreach (var entry in projectEntries)
        {
            var project = (Project)entry.Entity;
            project.CreatedAt = DateTime.UtcNow;
        }

        var commentEntries = ChangeTracker.Entries()
            .Where(e => e.Entity is Comment && e.State == EntityState.Added);

        foreach (var entry in commentEntries)
        {
            var comment = (Comment)entry.Entity;
            comment.CreatedAt = DateTime.UtcNow;
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}