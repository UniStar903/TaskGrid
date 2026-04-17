using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Api.DTOs;

public class CreateCommentRequest
{
    [Required]
    [StringLength(50)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Body { get; set; } = string.Empty;
}

public class CommentResponse
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public string Author { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}