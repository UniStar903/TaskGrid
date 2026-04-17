using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.DTOs;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public class CommentService : ICommentService
{
    private readonly AppDbContext _context;

    public CommentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CommentResponse>> GetCommentsByTaskIdAsync(int taskId)
    {
        var comments = await _context.Comments
            .Where(c => c.TaskId == taskId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        return comments.Select(c => new CommentResponse
        {
            Id = c.Id,
            TaskId = c.TaskId,
            Author = c.Author,
            Body = c.Body,
            CreatedAt = c.CreatedAt
        });
    }

    public async Task<CommentResponse> CreateCommentAsync(int taskId, CreateCommentRequest request)
    {
        // Validate task exists
        if (!await _context.Tasks.AnyAsync(t => t.Id == taskId))
        {
            throw new KeyNotFoundException("Task not found.");
        }

        var comment = new Comment
        {
            TaskId = taskId,
            Author = request.Author,
            Body = request.Body
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return new CommentResponse
        {
            Id = comment.Id,
            TaskId = comment.TaskId,
            Author = comment.Author,
            Body = comment.Body,
            CreatedAt = comment.CreatedAt
        };
    }

    public async Task<bool> DeleteCommentAsync(int id)
    {
        var comment = await _context.Comments.FindAsync(id);
        if (comment == null) return false;

        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
        return true;
    }
}