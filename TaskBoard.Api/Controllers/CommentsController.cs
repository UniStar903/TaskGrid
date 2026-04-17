using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Controllers;

[ApiController]
[Route("api")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet("tasks/{taskId}/comments")]
    public async Task<ActionResult<IEnumerable<CommentResponse>>> GetComments(int taskId)
    {
        var comments = await _commentService.GetCommentsByTaskIdAsync(taskId);
        return Ok(comments);
    }

    [HttpPost("tasks/{taskId}/comments")]
    public async Task<ActionResult<CommentResponse>> CreateComment(int taskId, CreateCommentRequest request)
    {
        try
        {
            var comment = await _commentService.CreateCommentAsync(taskId, request);
            return CreatedAtAction(nameof(GetComments), new { taskId = comment.TaskId }, comment);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("comments/{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var result = await _commentService.DeleteCommentAsync(id);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }
}