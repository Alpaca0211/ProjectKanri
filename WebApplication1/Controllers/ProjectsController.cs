using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Controllers;

[Authorize]
public class ProjectsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    public ProjectsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    { _db = db; _userManager = userManager; }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var projects = await _db.Projects.Where(p => p.UserId == userId).OrderByDescending(p=>p.UpdatedAt).ToListAsync();
        return View(projects);
    }

    public async Task<IActionResult> Details(int id)
    {
        var project = await _db.Projects.Include(p=>p.Tasks).FirstOrDefaultAsync(p=>p.ProjectId==id);
        if (project==null) return NotFound();
        var vm = new ProjectDetailViewModel{ Project = project, Tasks = project.Tasks.OrderByDescending(t=>t.UpdatedAt).ToList() };
        return View(vm);
    }

    [Authorize(Roles="Admin,ProjectManager")]
    public IActionResult Create() => View(new ProjectEditViewModel());

    [HttpPost,Authorize(Roles="Admin,ProjectManager"),ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectEditViewModel vm)
    {
        if(!ModelState.IsValid) return View(vm);
        var userId = _userManager.GetUserId(User)!;
        var entity = new Project{ Title=vm.Title, Description=vm.Description, StartDate=vm.StartDate, EndDate=vm.EndDate, UserId=userId };
        _db.Projects.Add(entity);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = entity.ProjectId });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await _db.Projects.FindAsync(id);
        if (p==null) return NotFound();
        var userId = _userManager.GetUserId(User);
        if(!(User.IsInRole("Admin") || User.IsInRole("ProjectManager") || p.UserId==userId)) return Forbid();
        return View(new ProjectEditViewModel{ ProjectId=p.ProjectId, Title=p.Title, Description=p.Description, StartDate=p.StartDate, EndDate=p.EndDate });
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProjectEditViewModel vm)
    {
        if(!ModelState.IsValid) return View(vm);
        var p = await _db.Projects.FindAsync(vm.ProjectId);
        if(p==null) return NotFound();
        var userId = _userManager.GetUserId(User);
        if(!(User.IsInRole("Admin") || User.IsInRole("ProjectManager") || p.UserId==userId)) return Forbid();
        p.Title = vm.Title; p.Description=vm.Description; p.StartDate=vm.StartDate; p.EndDate=vm.EndDate; p.UpdatedAt=DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = p.ProjectId });
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Projects.FindAsync(id);
        if(p!=null){
            var userId = _userManager.GetUserId(User);
            if(!(User.IsInRole("Admin") || User.IsInRole("ProjectManager") || p.UserId==userId)) return Forbid();
            _db.Projects.Remove(p); await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
