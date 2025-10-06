using System;

namespace WebApplication1.Models;

public class Attachment
{
    public int AttachmentId { get; set; }
    public int TaskId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string StoredPath { get; set; } = string.Empty; // relative path
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public TaskItem? Task { get; set; }
}

