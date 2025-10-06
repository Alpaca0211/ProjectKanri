using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using WebApplication1.Models;

namespace WebApplication1.Models.ViewModels;

public class ProjectDetailViewModel
{
    public Project Project { get; set; } = default!;
    public List<TaskItem> Tasks { get; set; } = new();
    public double CompletionRate => Tasks.Count==0?0: (double)Tasks.Count(t=>t.Status=="完了")/Tasks.Count *100.0;
}

public class ProjectEditViewModel
{
    public int? ProjectId { get; set; }
    [Required, MaxLength(255)] public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [DataType(DataType.Date)] public DateTime? StartDate { get; set; }
    [DataType(DataType.Date)] public DateTime? EndDate { get; set; }
}

public class ProfileViewModel
{
    public ApplicationUser User { get; set; } = default!;
    public List<Project> OwnedProjects { get; set; } = new();
    public List<TaskItem> RecentTasks { get; set; } = new();
}

public class ProfileEditViewModel
{
    [MaxLength(150)] public string? DisplayName { get; set; }
    [MaxLength(150)] public string? Position { get; set; }
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    public bool EmailNotificationEnabled { get; set; }
}
