using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public interface ITaskService
{
    Task<TaskListResponse> GetTasksAsync(int projectId, Status? status, Priority? priority, string? sortBy, string? sortDir, int page, int pageSize);
    Task<TaskResponse?> GetTaskByIdAsync(int id);
    Task<TaskSummaryResponse> CreateTaskAsync(int projectId, CreateTaskRequest request);
    Task<TaskResponse?> UpdateTaskAsync(int id, UpdateTaskRequest request);
    Task<bool> DeleteTaskAsync(int id);
}