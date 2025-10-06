using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace WebApplication1.Services;

public interface IFileStorageService
{
    Task<(string storedPath,long size)> SaveAsync(IFormFile file);
}

