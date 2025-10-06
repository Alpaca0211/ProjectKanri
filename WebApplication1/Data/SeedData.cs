using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public static class SeedData
{
    private static readonly string[] Roles = new[] { "Admin", "ProjectManager", "Member" };

    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        foreach (var r in Roles)
        {
            if (!await roleManager.RoleExistsAsync(r))
            {
                await roleManager.CreateAsync(new IdentityRole(r));
            }
        }

        var adminEmail = "admin@example.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                DisplayName = "Administrator",
                Position = "Admin"
            };
            await userManager.CreateAsync(admin, "Admin#123");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        // サンプルデータ (存在しない場合のみ)
        if(!await context.Projects.AnyAsync())
        {
            var project = new Project{ Title = "サンプルプロジェクト", Description="初期シードされたプロジェクト", UserId = admin.Id, StartDate=DateTime.UtcNow.Date };
            context.Projects.Add(project);
            await context.SaveChangesAsync();
            var task = new TaskItem{ ProjectId = project.ProjectId, Title="最初のタスク", Description="サンプルタスク", Priority="高", Status="進行中", AssignedUserId=admin.Id, DueDate=DateTime.UtcNow.Date.AddDays(7)};
            context.Tasks.Add(task);
            await context.SaveChangesAsync();
        }
    }
}
