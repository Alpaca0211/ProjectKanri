using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Comment
{
    public int CommentId { get; set; }
    public int TaskId { get; set; }
    public string UserId { get; set; } = default!;
    [Required]
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public TaskItem? Task { get; set; }
    public ApplicationUser? User { get; set; }
}

