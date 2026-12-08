using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;

namespace SkillPledge.Controllers;

public class ProjectsController(ApplicationDbContext context) : Controller
{
    // GET: /Projects – all projects as cards, newest first
    public async Task<IActionResult> Index()
    {
        var projects = await context.Projects
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.SkillsNeeded)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(projects);
    }

    // GET: /Projects/Details/5 – description and pledges; unknown id returns 404
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var project = await context.Projects
            .AsNoTracking()
            .Include(p => p.Owner)
            .Include(p => p.SkillsNeeded)
            .Include(p => p.Pledges).ThenInclude(pl => pl.User)
            .Include(p => p.Pledges).ThenInclude(pl => pl.Skill)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        return View(project);
    }
}
