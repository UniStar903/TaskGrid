using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskBoard.Api.Models;

public enum Priority
{
    Low,
    Medium,
    High,
    Critical
}

public enum Status
{
    Todo,
    InProgress,
    Review,
    Done
}

public class Task
{
    public int Id { get; set; }

    [Required]
    public int ProjectId { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    public Priority Priority { get; set; }

    [Required]
    public Status Status { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    [ForeignKey("ProjectId")]
    public Project Project { get; set; } = null!;

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}