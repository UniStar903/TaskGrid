using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Api.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    // Navigation property
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
}