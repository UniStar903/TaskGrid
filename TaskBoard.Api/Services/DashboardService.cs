using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardResponse> GetDashboardDataAsync()
    {
        var totalProjects = await _context.Projects.CountAsync();

        var tasksByStatus = await _context.Tasks
            .GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.Status.ToString(), g => g.Count);

        var now = DateTime.UtcNow;
        var overdueTasks = await _context.Tasks
            .CountAsync(t => t.DueDate.HasValue && t.DueDate.Value < now && t.Status != Status.Done);

        var dueWithin7Days = await _context.Tasks
            .CountAsync(t => t.DueDate.HasValue &&
                           t.DueDate.Value >= now &&
                           t.DueDate.Value <= now.AddDays(7) &&
                           t.Status != Status.Done);

        return new DashboardResponse
        {
            TotalProjects = totalProjects,
            TasksByStatus = tasksByStatus,
            OverdueTasks = overdueTasks,
            DueWithin7Days = dueWithin7Days
        };
    }
}