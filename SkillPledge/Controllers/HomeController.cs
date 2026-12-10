using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers
{
    public class HomeController(ApplicationDbContext context) : Controller
    {
        // GET: / – live numbers and the newest open projects
        public async Task<IActionResult> Index()
        {
            var today = ProjectRules.Today;

            var model = new HomeViewModel
            {
                ProjectCount = await context.Projects.CountAsync(),
                OpenProjectCount = await context.Projects
                    .CountAsync(p => p.Status == ProjectStatus.Open && p.Deadline >= today),
                PledgeCount = await context.Pledges.CountAsync(),
                TotalHours = await context.Pledges.SumAsync(p => p.Hours),
                NewestOpenProjects = await context.Projects
                    .AsNoTracking()
                    .Include(p => p.Owner)
                    .Include(p => p.SkillsNeeded)
                    .Include(p => p.Pledges)
                    .Where(p => p.Status == ProjectStatus.Open && p.Deadline >= today)
                    .OrderByDescending(p => p.CreatedAt)
                    .Take(3)
                    .AsSplitQuery()
                    .ToListAsync()
            };

            model.MostWantedSkills = await GetMostWantedSkillsAsync(today);

            return View(model);
        }

        // Top 5 skills that open projects still need (a skill with a pledge counts as covered)
        private async Task<List<SkillDemand>> GetMostWantedSkillsAsync(DateOnly today)
        {
            var openProjects = await context.Projects
                .AsNoTracking()
                .Include(p => p.SkillsNeeded)
                .Include(p => p.Pledges)
                .Where(p => p.Status == ProjectStatus.Open && p.Deadline >= today)
                .AsSplitQuery()
                .ToListAsync();

            return openProjects
                .SelectMany(p => p.SkillsNeeded.Where(s => !p.IsSkillCovered(s.Id)))
                .GroupBy(s => new { s.Id, s.Name })
                .Select(g => new SkillDemand(g.Key.Id, g.Key.Name, g.Count()))
                .OrderByDescending(d => d.ProjectCount)
                .ThenBy(d => d.Name)
                .Take(5)
                .ToList();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Friendly page for status codes without content, e.g. 404 (see UseStatusCodePagesWithReExecute)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult HttpStatus(int code)
        {
            Response.StatusCode = code;
            return code == StatusCodes.Status404NotFound ? View("NotFound") : View("StatusError", code);
        }
    }
}
