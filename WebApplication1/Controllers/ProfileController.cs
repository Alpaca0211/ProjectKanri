using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;

namespace WebApplication1.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;
    public ProfileController(UserManager<ApplicationUser> userManager, ApplicationDbContext db){ _userManager=userManager; _db=db; }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User) ?? throw new Exception("User not found");
        var projects = await _db.Projects.Where(p=>p.UserId==user.Id).OrderByDescending(p=>p.CreatedAt).ToListAsync();
        var tasks = await _db.Tasks.Include(t=>t.Project).Where(t=>t.AssignedUserId==user.Id).OrderByDescending(t=>t.UpdatedAt).Take(20).ToListAsync();
        var vm = new ProfileViewModel{ User=user, OwnedProjects=projects, RecentTasks=tasks };
        return View(vm);
    }

    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User) ?? throw new Exception("User not found");
        return View(new ProfileEditViewModel{ DisplayName=user.DisplayName, Position=user.Position, Email=user.Email!, EmailNotificationEnabled=user.EmailNotificationEnabled });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileEditViewModel vm)
    {
        if(!ModelState.IsValid) return View(vm);
        var user = await _userManager.GetUserAsync(User) ?? throw new Exception("User not found");
        user.DisplayName = vm.DisplayName; user.Position = vm.Position; user.Email = vm.Email; user.UserName = vm.Email; user.EmailNotificationEnabled = vm.EmailNotificationEnabled; user.UpdatedAt=DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        return RedirectToAction(nameof(Index));
    }
}
