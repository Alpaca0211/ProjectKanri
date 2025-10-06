using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;
using WebApplication1.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers;

[Authorize]
public class TasksController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly INotificationService _notify;
    private readonly IFileStorageService _fileStorage;
    public TasksController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, INotificationService notify, IFileStorageService fileStorage)
    { _db=db; _userManager=userManager; _notify=notify; _fileStorage=fileStorage; }

    public async Task<IActionResult> Details(int id)
    {
        var task = await _db.Tasks.Include(t=>t.Project).Include(t=>t.Comments).ThenInclude(c=>c.User).Include(t=>t.Attachments).FirstOrDefaultAsync(t=>t.TaskId==id);
        if(task==null) return NotFound();
        return View(task);
    }

    public IActionResult Create(int projectId)
    {
        ViewBag.Users = new SelectList(_userManager.Users.ToList(), "Id", "Email");
        return View(new TaskEditViewModel{ ProjectId=projectId });
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TaskEditViewModel vm)
    {
        if(!ModelState.IsValid){ ViewBag.Users=new SelectList(_userManager.Users.ToList(),"Id","Email"); return View(vm);} 
        var entity = new TaskItem{ ProjectId=vm.ProjectId, Title=vm.Title, Description=vm.Description, Status=vm.Status, Priority=vm.Priority, DueDate=vm.DueDate, AssignedUserId=vm.AssignedUserId };
        _db.Tasks.Add(entity);
        await _db.SaveChangesAsync();
        if(entity.AssignedUserId!=null) await _notify.CreateAsync(entity.AssignedUserId,$"タスク'{entity.Title}'があなたに割り当てられました。");
        return RedirectToAction("Details","Projects", new { id = vm.ProjectId });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var t = await _db.Tasks.FindAsync(id);
        if(t==null) return NotFound();
        var userId = _userManager.GetUserId(User);
        if(!(User.IsInRole("Admin") || User.IsInRole("ProjectManager") || t.AssignedUserId==userId)) return Forbid();
        ViewBag.Users = new SelectList(_userManager.Users.ToList(), "Id", "Email", t.AssignedUserId);
        return View(new TaskEditViewModel{ TaskId=t.TaskId, ProjectId=t.ProjectId, Title=t.Title, Description=t.Description, Status=t.Status, Priority=t.Priority, DueDate=t.DueDate, AssignedUserId=t.AssignedUserId });
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TaskEditViewModel vm)
    {
        if(!ModelState.IsValid){ ViewBag.Users=new SelectList(_userManager.Users.ToList(),"Id","Email", vm.AssignedUserId); return View(vm);} 
        var t = await _db.Tasks.FindAsync(vm.TaskId);
        if(t==null) return NotFound();
        var userId = _userManager.GetUserId(User);
        if(!(User.IsInRole("Admin") || User.IsInRole("ProjectManager") || t.AssignedUserId==userId)) return Forbid();
        t.Title=vm.Title; t.Description=vm.Description; t.Status=vm.Status; t.Priority=vm.Priority; t.DueDate=vm.DueDate; t.AssignedUserId=vm.AssignedUserId; t.UpdatedAt=DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return RedirectToAction("Details","Projects", new { id = t.ProjectId });
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await _db.Tasks.FindAsync(id);
        if(t!=null){ var userId = _userManager.GetUserId(User); if(!(User.IsInRole("Admin") || User.IsInRole("ProjectManager") || t.AssignedUserId==userId)) return Forbid(); var pid = t.ProjectId; _db.Tasks.Remove(t); await _db.SaveChangesAsync(); return RedirectToAction("Details","Projects", new { id = pid}); }
        return RedirectToAction("Index","Projects");
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int taskId, string content, IFormFile? file)
    {
        var task = await _db.Tasks.FindAsync(taskId);
        if(task==null) return NotFound();
        var userId = _userManager.GetUserId(User)!;
        var comment = new Comment{ TaskId=taskId, UserId=userId, Content=content };
        _db.Comments.Add(comment);
        if(file!=null && file.Length>0){
            try{
                var (stored,size) = await _fileStorage.SaveAsync(file);
                _db.Attachments.Add(new Attachment{ TaskId=taskId, FileName=file.FileName, StoredPath=stored, FileSize=size });
            }catch(Exception ex){ TempData["UploadError"] = ex.Message; }
        }
        await _db.SaveChangesAsync();
        if(task.AssignedUserId!=null && task.AssignedUserId!=userId) await _notify.CreateAsync(task.AssignedUserId,$"タスク'{task.Title}'にコメントが追加されました。");
        return RedirectToAction(nameof(Details), new { id = taskId });
    }

    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, string status)
    {
        var t = await _db.Tasks.FindAsync(id);
        if(t==null) return NotFound();
        var userId = _userManager.GetUserId(User);
        if(!(User.IsInRole("Admin") || User.IsInRole("ProjectManager") || t.AssignedUserId==userId)) return Forbid();
        t.Status = status; t.UpdatedAt=DateTime.UtcNow; await _db.SaveChangesAsync();
        if(t.AssignedUserId!=null) await _notify.CreateAsync(t.AssignedUserId,$"タスク'{t.Title}'のステータスが{status}になりました。");
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> My()
    {
        var userId = _userManager.GetUserId(User)!;
        var tasks = await _db.Tasks.Include(t=>t.Project).Where(t=>t.AssignedUserId==userId).OrderBy(t=>t.DueDate).ToListAsync();
        return View(tasks);
    }

    [Authorize(Roles="Admin,ProjectManager")]
    [ActionName("User")]
    public async Task<IActionResult> UserTasks(string id)
    {
        var target = await _userManager.FindByIdAsync(id);
        if(target==null) return NotFound();
        var tasks = await _db.Tasks.Include(t=>t.Project).Where(t=>t.AssignedUserId==id).OrderBy(t=>t.DueDate).ToListAsync();
        ViewBag.TargetUser = target;
        return View("User", tasks);
    }
}
