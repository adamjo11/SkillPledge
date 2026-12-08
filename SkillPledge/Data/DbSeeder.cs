using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        await db.Database.MigrateAsync();

        if (await db.Projects.AnyAsync()
            || await db.Skills.AnyAsync()
            || await db.Pledges.AnyAsync()
            || await db.Users.AnyAsync())
        {
            return;
        }

        var users = new[]
        {
            new IdentityUser { UserName = "maya.chen@example.com", Email = "maya.chen@example.com", EmailConfirmed = true },
            new IdentityUser { UserName = "leo.martinez@example.com", Email = "leo.martinez@example.com", EmailConfirmed = true }
        };

        foreach (var user in users)
        {
            var result = await userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Could not create development seed user '{user.Email}': {errors}");
            }
        }

        var skills = new[]
        {
            "Marketing", "Business plan", "Graphic design", "UX design",
            "Web development", "Mobile development", "Data analysis",
            "Financial planning", "Legal advice", "Social media",
            "Photography & video", "Copywriting"
        }.Select(name => new Skill { Name = name }).ToList();

        var maya = users[0];
        var leo = users[1];
        var now = DateTime.UtcNow;
        var projects = new[]
        {
            new Project
            {
                Title = "Campus food-waste exchange",
                Description = "An environmental science group is building a campus-wide system to redirect untouched dining-hall food to local community fridges.",
                Deadline = DateOnly.FromDateTime(now.AddMonths(2)),
                Status = ProjectStatus.InProgress,
                OwnerId = maya.Id,
                CreatedAt = now.AddDays(-4),
                SkillsNeeded = [FindSkill(skills, "Web development"), FindSkill(skills, "Data analysis"), FindSkill(skills, "Marketing")]
            },
            new Project
            {
                Title = "Accessible study planner",
                Description = "Education students are designing a simple study-planning resource with accessible layouts and practical guidance for neurodiverse learners.",
                Deadline = DateOnly.FromDateTime(now.AddMonths(3)),
                OwnerId = leo.Id,
                CreatedAt = now.AddDays(-2),
                SkillsNeeded = [FindSkill(skills, "UX design"), FindSkill(skills, "Graphic design"), FindSkill(skills, "Copywriting")]
            },
            new Project
            {
                Title = "Student makers market",
                Description = "A business society is organizing a low-cost market for student makers and needs a clear launch plan, promotion, and budgeting support.",
                Deadline = DateOnly.FromDateTime(now.AddMonths(1)),
                Status = ProjectStatus.InProgress,
                OwnerId = leo.Id,
                CreatedAt = now.AddDays(-1),
                SkillsNeeded = [FindSkill(skills, "Business plan"), FindSkill(skills, "Financial planning"), FindSkill(skills, "Social media")]
            },
            new Project
            {
                Title = "Stories from the riverside",
                Description = "Journalism and photography students are creating a short documentary series about the people and history of the city riverfront.",
                Deadline = DateOnly.FromDateTime(now.AddMonths(4)),
                OwnerId = maya.Id,
                CreatedAt = now,
                SkillsNeeded = [FindSkill(skills, "Photography & video"), FindSkill(skills, "Copywriting"), FindSkill(skills, "Legal advice")]
            }
        };

        db.Skills.AddRange(skills);
        db.Projects.AddRange(projects);
        db.Pledges.AddRange(
            new Pledge
            {
                Project = projects[0],
                UserId = leo.Id,
                Skill = FindSkill(skills, "Web development"),
                Hours = 8,
                Message = "I can help build the first version of the food exchange site.",
                CreatedAt = now.AddHours(-18)
            },
            new Pledge
            {
                Project = projects[2],
                UserId = maya.Id,
                Skill = FindSkill(skills, "Social media"),
                Hours = 5,
                Message = "Happy to help plan the launch campaign and social posts.",
                CreatedAt = now.AddHours(-6)
            });

        await db.SaveChangesAsync();
    }

    private static Skill FindSkill(IEnumerable<Skill> skills, string name) =>
        skills.Single(skill => skill.Name == name);
}
