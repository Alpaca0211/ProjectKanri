using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.ViewModels;

public class TaskEditViewModel
{
    public int? TaskId { get; set; }
    public int ProjectId { get; set; }
    [Required, MaxLength(255)] public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [MaxLength(50)] public string Status { get; set; } = "未着手";
    [MaxLength(50)] public string Priority { get; set; } = "中";
    public DateTime? DueDate { get; set; }
    public string? AssignedUserId { get; set; }
}

