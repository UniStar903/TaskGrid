using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Controllers;

[ApiController]
[Route("api")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet("projects/{projectId}/tasks")]
    public async Task<ActionResult<TaskListResponse>> GetTasks(
        int projectId,
        [FromQuery] Status? status,
        [FromQuery] Priority? priority,
        [FromQuery] string? sortBy,
        [FromQuery] string? sortDir,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 50)
        {
            return BadRequest(new { errors = new { General = new[] { "Invalid pagination parameters." } } });
        }

        var result = await _taskService.GetTasksAsync(projectId, status, priority, sortBy, sortDir, page, pageSize);
        return Ok(result);
    }

    [HttpGet("tasks/{id}")]
    public async Task<ActionResult<TaskResponse>> GetTask(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null)
        {
            return NotFound();
        }
        return Ok(task);
    }

    [HttpPost("projects/{projectId}/tasks")]
    public async Task<ActionResult<TaskSummaryResponse>> CreateTask(int projectId, CreateTaskRequest request)
    {
        try
        {
            var task = await _taskService.CreateTaskAsync(projectId, request);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { errors = new { DueDate = new[] { ex.Message } } });
        }
    }

    [HttpPut("tasks/{id}")]
    public async Task<IActionResult> UpdateTask(int id, UpdateTaskRequest request)
    {
        try
        {
            var task = await _taskService.UpdateTaskAsync(id, request);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { errors = new { DueDate = new[] { ex.Message } } });
        }
    }

    [HttpDelete("tasks/{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var result = await _taskService.DeleteTaskAsync(id);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }
}