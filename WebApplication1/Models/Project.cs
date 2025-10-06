using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WebApplication1.Models;

namespace WebApplication1.Models;

public class Project
{
    public int ProjectId { get; set; }
    public string UserId { get; set; } = default!; // Owner
    [Required, MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }
    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? Owner { get; set; }
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}

