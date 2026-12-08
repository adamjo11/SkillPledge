using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data;

// Applies migrations and adds demo data. Called from Program.cs only in Development.
public static class DbSeeder
{
    // Demo accounts for local testing only (Development database, never production)
    public const string DemoPassword = "Demo123!";
    public const string AnnaEmail = "anna@skillpledge.test";
    public const string BenEmail = "ben@skillpledge.test";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        await db.Database.MigrateAsync();

        // Only seed an empty database
        if (await db.Skills.AnyAsync() || await db.Projects.AnyAsync())
        {
            return;
        }

        // 12 skills
        string[] names =
        [
            "Marketing", "Business plan", "Graphic design", "UX design", "Web development",
            "Mobile development", "Data analysis", "Financial planning", "Legal advice",
            "Social media", "Photography & video", "Copywriting"
        ];
        var skills = names.ToDictionary(n => n, n => new Skill { Name = n });
        db.Skills.AddRange(skills.Values);

        // 2 demo users
        var anna = await GetOrCreateUserAsync(userManager, AnnaEmail);
        var ben = await GetOrCreateUserAsync(userManager, BenEmail);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var now = DateTime.UtcNow;

        // 4 realistic projects from different study fields
        var foodApp = new Project
        {
            Title = "Campus food-waste app",
            Description = "Computer science students build an app that lets campus cafeterias offer " +
                          "leftover meals at a discount at the end of the day. We need help with the " +
                          "user experience and a plan to get cafeterias on board.",
            Deadline = today.AddDays(45),
            Status = ProjectStatus.Open,
            CreatedAt = now.AddDays(-1),
            OwnerId = anna.Id,
            SkillsNeeded = [skills["UX design"], skills["Mobile development"], skills["Marketing"]]
        };

        var budgetCoach = new Project
        {
            Title = "Student budget coaching sessions",
            Description = "Finance students want to run free monthly workshops that teach first-year " +
                          "students how to plan their budget, save and avoid debt. We need someone " +
                          "to design the material and promote the sessions.",
            Deadline = today.AddDays(30),
            Status = ProjectStatus.Open,
            CreatedAt = now.AddDays(-3),
            OwnerId = ben.Id,
            SkillsNeeded = [skills["Financial planning"], skills["Graphic design"], skills["Social media"]]
        };

        var exhibition = new Project
        {
            Title = "Photo exhibition: cities of our exchange",
            Description = "Art students collect photos from Erasmus students of the cities they live in " +
                          "and turn them into an exhibition with short texts. We need help with " +
                          "photography, writing and a small website.",
            Deadline = today.AddDays(60),
            Status = ProjectStatus.InProgress,
            CreatedAt = now.AddDays(-7),
            OwnerId = anna.Id,
            SkillsNeeded = [skills["Photography & video"], skills["Copywriting"], skills["Web development"]]
        };

        var legalClinic = new Project
        {
            Title = "Start-up legal check for student founders",
            Description = "Law students prepared a checklist that helps student founders choose a company " +
                          "form and write simple terms and conditions. The pilot is finished; we now " +
                          "analyse the feedback.",
            Deadline = today.AddDays(-5),
            Status = ProjectStatus.Completed,
            CreatedAt = now.AddDays(-30),
            OwnerId = ben.Id,
            SkillsNeeded = [skills["Legal advice"], skills["Business plan"], skills["Data analysis"]]
        };

        db.Projects.AddRange(foodApp, budgetCoach, exhibition, legalClinic);

        // 2 pledges
        db.Pledges.AddRange(
            new Pledge
            {
                Project = foodApp,
                UserId = ben.Id,
                Skill = skills["Marketing"],
                Hours = 10,
                Message = "I can write the pitch for the cafeteria managers.",
                CreatedAt = now.AddHours(-12)
            },
            new Pledge
            {
                Project = budgetCoach,
                UserId = anna.Id,
                Skill = skills["Graphic design"],
                Hours = 6,
                Message = "Happy to design the slides and a poster.",
                CreatedAt = now.AddDays(-2)
            });

        await db.SaveChangesAsync();
    }

    private static async Task<IdentityUser> GetOrCreateUserAsync(UserManager<IdentityUser> userManager, string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null)
        {
            return user;
        }

        user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, DemoPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Could not create demo user {email}: {errors}");
        }

        return user;
    }
}
