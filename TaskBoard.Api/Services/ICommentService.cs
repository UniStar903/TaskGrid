using TaskBoard.Api.DTOs;

namespace TaskBoard.Api.Services;

public interface ICommentService
{
    Task<IEnumerable<CommentResponse>> GetCommentsByTaskIdAsync(int taskId);
    Task<CommentResponse> CreateCommentAsync(int taskId, CreateCommentRequest request);
    Task<bool> DeleteCommentAsync(int id);
}