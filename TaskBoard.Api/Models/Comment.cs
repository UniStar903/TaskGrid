using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskBoard.Api.Models;

public class Comment
{
    public int Id { get; set; }

    [Required]
    public int TaskId { get; set; }

    [Required]
    [StringLength(50)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Body { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    // Navigation property
    [ForeignKey("TaskId")]
    public Task Task { get; set; } = null!;
}