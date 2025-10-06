using System.Threading.Tasks;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace WebApplication1.Services;

public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSender _emailSender;
    public NotificationService(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IEmailSender emailSender)
    { _db = db; _userManager = userManager; _emailSender = emailSender; }

    public async Task CreateAsync(string userId, string message)
    {
        _db.Notifications.Add(new Notification { UserId = userId, Message = message });
        await _db.SaveChangesAsync();
        var user = await _userManager.FindByIdAsync(userId);
        if(user!=null && user.EmailNotificationEnabled && user.EmailConfirmed && !string.IsNullOrEmpty(user.Email))
        {
            await _emailSender.SendEmailAsync(user.Email, "通知", message);
        }
    }
}
