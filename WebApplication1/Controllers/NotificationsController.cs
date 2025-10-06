using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Authorize]
public class NotificationsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    public NotificationsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager){ _db=db; _userManager=userManager; }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var list = await _db.Notifications.Where(n=>n.UserId==userId).OrderByDescending(n=>n.CreatedAt).Take(100).ToListAsync();
        return View(list);
    }

    [HttpPost]
    public async Task<IActionResult> MarkRead(int id)
    {
        var n = await _db.Notifications.FindAsync(id);
        if(n!=null){ n.IsRead=true; await _db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}
