using System;

namespace WebApplication1.Models;

public class Notification
{
    public int NotificationId { get; set; }
    public string UserId { get; set; } = default!;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? User { get; set; }
}

