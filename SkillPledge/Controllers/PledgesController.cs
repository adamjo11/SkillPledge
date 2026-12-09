using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

// Offer knowledge to a project (pledge) and withdraw it again
[Authorize]
public class PledgesController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    // GET: /Pledges/Create?projectId=5
    public async Task<IActionResult> Create(int? projectId)
    {
        if (projectId is null)
        {
            return NotFound();
        }

        var project = await LoadProjectAsync(projectId.Value);
        if (project is null)
        {
            return NotFound();
        }

        var problem = CheckCanPledge(project);
        if (problem is not null)
        {
            TempData["Warning"] = problem;
            return RedirectToAction("Details", "Projects", new { id = project.Id });
        }

        var model = new PledgeFormViewModel { ProjectId = project.Id };
        FillProject(model, project);
        return View(model);
    }

    // POST: /Pledges/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PledgeFormViewModel model)
    {
        var project = await LoadProjectAsync(model.ProjectId);
        if (project is null)
        {
            return NotFound();
        }

        var problem = CheckCanPledge(project);
        if (problem is not null)
        {
            TempData["Warning"] = problem;
            return RedirectToAction("Details", "Projects", new { id = project.Id });
        }

        // Only a skill this project needs can be pledged
        if (model.SkillId is not null && !project.SkillsNeeded.Any(s => s.Id == model.SkillId))
        {
            ModelState.AddModelError(nameof(model.SkillId), "Choose one of the skills this project needs.");
        }

        if (!ModelState.IsValid)
        {
            FillProject(model, project);
            return View(model);
        }

        context.Pledges.Add(new Pledge
        {
            ProjectId = project.Id,
            UserId = userManager.GetUserId(User)!,
            SkillId = model.SkillId!.Value,
            Hours = model.Hours,
            Message = string.IsNullOrWhiteSpace(model.Message) ? null : model.Message.Trim()
        });
        await context.SaveChangesAsync();

        TempData["Success"] = $"Thank you! You offered {model.Hours} hours to \"{project.Title}\".";
        return RedirectToAction("Details", "Projects", new { id = project.Id });
    }

    // POST: /Pledges/Withdraw/7 – only your own pledge
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Withdraw(int id)
    {
        var pledge = await context.Pledges.FirstOrDefaultAsync(p => p.Id == id);
        if (pledge is null)
        {
            return NotFound();
        }

        if (pledge.UserId != userManager.GetUserId(User))
        {
            return Forbid();
        }

        context.Pledges.Remove(pledge);
        await context.SaveChangesAsync();

        TempData["Success"] = "Your pledge was withdrawn.";
        return RedirectToAction("Details", "Projects", new { id = pledge.ProjectId });
    }

    private Task<Project?> LoadProjectAsync(int id) =>
        context.Projects
            .AsNoTracking()
            .Include(p => p.SkillsNeeded)
            .FirstOrDefaultAsync(p => p.Id == id);

    // Returns a warning text when the current user may not pledge, otherwise null
    private string? CheckCanPledge(Project project)
    {
        if (project.OwnerId == userManager.GetUserId(User))
        {
            return "You cannot pledge to your own project.";
        }

        if (project.Status != ProjectStatus.Open)
        {
            return "Only open projects accept pledges.";
        }

        return null;
    }

    private static void FillProject(PledgeFormViewModel model, Project project)
    {
        model.ProjectTitle = project.Title;
        model.AvailableSkills = project.SkillsNeeded.OrderBy(s => s.Name).ToList();
    }
}
