using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.ViewComponents;

public class NotificationCountViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    public NotificationCountViewComponent(ApplicationDbContext db, UserManager<ApplicationUser> userManager){ _db=db; _userManager=userManager; }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if(!User.Identity?.IsAuthenticated ?? true) return Content("");
        var userId = _userManager.GetUserId(UserClaimsPrincipal)!;
        var count = await _db.Notifications.CountAsync(n=>n.UserId==userId && !n.IsRead);
        return Content(count==0 ? "" : $" ({count})");
    }
}

