using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class TaskItem
{
    public int TaskId { get; set; }
    public int ProjectId { get; set; }
    public string? AssignedUserId { get; set; }
    [Required, MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [MaxLength(50)] public string Status { get; set; } = "未着手"; // 未着手, 進行中, 完了
    [MaxLength(50)] public string Priority { get; set; } = "中"; // 高, 中, 低
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Project? Project { get; set; }
    public ApplicationUser? AssignedUser { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
}

