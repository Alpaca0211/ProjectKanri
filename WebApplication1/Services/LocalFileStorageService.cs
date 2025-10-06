using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using WebApplication1.Models.Options;

namespace WebApplication1.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _env;
    private readonly FileUploadOptions _options;
    private static readonly HashSet<string> DangerousExtensions = new(new[]{".exe",".dll",".bat",".cmd",".ps1",".js"}, System.StringComparer.OrdinalIgnoreCase);
    public LocalFileStorageService(IWebHostEnvironment env, IOptions<FileUploadOptions> options) { _env = env; _options = options.Value; }

    public async Task<(string storedPath,long size)> SaveAsync(IFormFile file)
    {
        if(file.Length == 0) throw new InvalidOperationException("空のファイルです");
        if(file.Length > _options.MaxSizeMB * 1024L * 1024L) throw new InvalidOperationException($"ファイルサイズが上限({_options.MaxSizeMB}MB)を超えています");
        var ext = Path.GetExtension(file.FileName) ?? string.Empty;
        if(DangerousExtensions.Contains(ext) || !_options.AllowedExtensions.Contains(ext, System.StringComparer.OrdinalIgnoreCase))
            throw new InvalidOperationException("許可されていない拡張子です");
        var uploadsRoot = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsRoot);
        var fileName = Guid.NewGuid() + ext;
        var storedPath = Path.Combine("uploads", fileName);
        await using var stream = File.Create(Path.Combine(_env.WebRootPath, storedPath));
        await file.CopyToAsync(stream);
        return (storedPath, file.Length);
    }
}
