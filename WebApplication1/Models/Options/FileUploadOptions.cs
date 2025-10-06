namespace WebApplication1.Models.Options;

public class FileUploadOptions
{
    public int MaxSizeMB { get; set; } = 10;
    public string[] AllowedExtensions { get; set; } = new [] { ".png", ".jpg", ".jpeg", ".pdf", ".txt", ".docx" }; 
}
