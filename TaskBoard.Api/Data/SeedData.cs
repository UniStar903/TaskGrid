using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Models;
using TaskModel = TaskBoard.Api.Models.Task;

namespace TaskBoard.Api.Data;

public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        // Seed Projects
        var project1 = new Project
        {
            Id = 1,
            Name = "Task Board Development",
            Description = "Building a comprehensive task management application",
            CreatedAt = new DateTime(2024, 4, 10, 0, 0, 0, DateTimeKind.Utc)
        };

        var project2 = new Project
        {
            Id = 2,
            Name = "Mobile App Redesign",
            Description = "Redesigning the mobile application UI/UX",
            CreatedAt = new DateTime(2024, 4, 15, 0, 0, 0, DateTimeKind.Utc)
        };

        modelBuilder.Entity<Project>().HasData(project1, project2);

        // Seed Tasks
        var tasks = new[]
        {
            new TaskModel
            {
                Id = 1,
                ProjectId = 1,
                Title = "Set up backend API",
                Description = "Create ASP.NET Core Web API with EF Core",
                Priority = Priority.High,
                Status = Status.Done,
                DueDate = DateTime.UtcNow.AddDays(2),
                CreatedAt = new DateTime(2024, 4, 11, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2024, 4, 13, 0, 0, 0, DateTimeKind.Utc)
            },
            new TaskModel
            {
                Id = 2,
                ProjectId = 1,
                Title = "Implement task CRUD operations",
                Description = "Add endpoints for creating, reading, updating tasks",
                Priority = Priority.Medium,
                Status = Status.InProgress,
                DueDate = DateTime.UtcNow.AddDays(5),
                CreatedAt = new DateTime(2024, 4, 12, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2024, 4, 14, 0, 0, 0, DateTimeKind.Utc)
            },
            new TaskModel
            {
                Id = 3,
                ProjectId = 1,
                Title = "Add filtering and sorting",
                Description = "Implement query parameters for task filtering",
                Priority = Priority.Low,
                Status = Status.Todo,
                DueDate = DateTime.UtcNow.AddDays(10),
                CreatedAt = new DateTime(2024, 4, 13, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2024, 4, 13, 0, 0, 0, DateTimeKind.Utc)
            },
            new TaskModel
            {
                Id = 4,
                ProjectId = 2,
                Title = "Create wireframes",
                Description = "Design initial wireframes for the new UI",
                Priority = Priority.High,
                Status = Status.Review,
                DueDate = DateTime.UtcNow.AddDays(-1),
                CreatedAt = new DateTime(2024, 4, 16, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2024, 4, 16, 0, 0, 0, DateTimeKind.Utc)
            },
            new TaskModel
            {
                Id = 5,
                ProjectId = 2,
                Title = "User testing",
                Description = "Conduct user testing sessions",
                Priority = Priority.Medium,
                Status = Status.Todo,
                DueDate = DateTime.UtcNow.AddDays(7),
                CreatedAt = new DateTime(2024, 4, 17, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2024, 4, 17, 0, 0, 0, DateTimeKind.Utc)
            }
        };

        modelBuilder.Entity<TaskModel>().HasData(tasks);

        // Seed Comments
        var comments = new[]
        {
            new Comment
            {
                Id = 1,
                TaskId = 1,
                Author = "John Doe",
                Body = "Backend setup completed successfully. All endpoints are working.",
                CreatedAt = new DateTime(2024, 4, 13, 0, 0, 0, DateTimeKind.Utc)
            },
            new Comment
            {
                Id = 2,
                TaskId = 2,
                Author = "Jane Smith",
                Body = "Started implementing the CRUD operations. Need to add validation.",
                CreatedAt = new DateTime(2024, 4, 14, 0, 0, 0, DateTimeKind.Utc)
            },
            new Comment
            {
                Id = 3,
                TaskId = 4,
                Author = "Bob Johnson",
                Body = "Wireframes look good. Ready for review.",
                CreatedAt = new DateTime(2024, 4, 16, 0, 0, 0, DateTimeKind.Utc)
            }
        };

        modelBuilder.Entity<Comment>().HasData(comments);
    }
}