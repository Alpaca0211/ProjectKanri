using System.Threading.Tasks;
using WebApplication1.Models;

namespace WebApplication1.Services;

public interface INotificationService
{
    Task CreateAsync(string userId, string message);
}
