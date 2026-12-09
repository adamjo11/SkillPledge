using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

// "My SkillPledge": my projects with their progress and the knowledge I offered
[Authorize]
public class DashboardController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    // GET: /Dashboard
    public async Task<IActionResult> Index()
    {
        var userId = userManager.GetUserId(User);

        var model = new DashboardViewModel
        {
            MyProjects = await context.Projects
                .AsNoTracking()
                .Include(p => p.SkillsNeeded)
                .Include(p => p.Pledges)
                .Where(p => p.OwnerId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .AsSplitQuery()
                .ToListAsync(),
            MyPledges = await context.Pledges
                .AsNoTracking()
                .Include(p => p.Project)
                .Include(p => p.Skill)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync()
        };

        return View(model);
    }
}
