using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    public DashboardController(ApplicationDbContext db, UserManager<ApplicationUser> userManager){ _db=db; _userManager=userManager; }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var projects = await _db.Projects.Include(p=>p.Tasks).Where(p=>p.UserId==userId).ToListAsync();
        var model = projects.Select(p=> new {
            p.ProjectId,
            p.Title,
            Total = p.Tasks.Count,
            Done = p.Tasks.Count(t=>t.Status=="完了"),
            Progress = p.Tasks.Count==0?0: (double)p.Tasks.Count(t=>t.Status=="完了")/p.Tasks.Count*100.0
        }).ToList();
        return View(model);
    }
}

