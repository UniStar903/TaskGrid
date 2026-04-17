using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public class ProjectService : IProjectService
{
    private readonly AppDbContext _context;

    public ProjectService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProjectResponse>> GetAllProjectsAsync()
    {
        var projects = await _context.Projects
            .Include(p => p.Tasks)
            .ToListAsync();

        return projects.Select(p => new ProjectResponse
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedAt = p.CreatedAt,
            TaskCount = p.Tasks.Count
        });
    }

    public async Task<ProjectDetailResponse?> GetProjectByIdAsync(int id)
    {
        var project = await _context.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project == null) return null;

        return new ProjectDetailResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            Tasks = project.Tasks.Select(t => new TaskSummaryResponse
            {
                Id = t.Id,
                Title = t.Title,
                Priority = t.Priority,
                Status = t.Status,
                DueDate = t.DueDate,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            }).ToList()
        };
    }

    public async Task<ProjectResponse> CreateProjectAsync(CreateProjectRequest request)
    {
        // Check for duplicate name
        if (await _context.Projects.AnyAsync(p => p.Name == request.Name))
        {
            throw new InvalidOperationException("A project with this name already exists.");
        }

        var project = new Project
        {
            Name = request.Name,
            Description = request.Description
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            TaskCount = 0
        };
    }

    public async Task<ProjectResponse?> UpdateProjectAsync(int id, UpdateProjectRequest request)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return null;

        // Check for duplicate name (excluding current project)
        if (await _context.Projects.AnyAsync(p => p.Name == request.Name && p.Id != id))
        {
            throw new InvalidOperationException("A project with this name already exists.");
        }

        project.Name = request.Name;
        project.Description = request.Description;

        await _context.SaveChangesAsync();

        // Get updated task count
        var taskCount = await _context.Tasks.CountAsync(t => t.ProjectId == id);

        return new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            TaskCount = taskCount
        };
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return false;

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
        return true;
    }
}