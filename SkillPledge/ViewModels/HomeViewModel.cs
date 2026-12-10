using SkillPledge.Models;

namespace SkillPledge.ViewModels;

// Live numbers and the newest open projects for the home page
public class HomeViewModel
{
    public int ProjectCount { get; set; }
    public int OpenProjectCount { get; set; }
    public int PledgeCount { get; set; }
    public int TotalHours { get; set; }
    public List<Project> NewestOpenProjects { get; set; } = [];

    // Skills that the most open projects still need (not covered by a pledge yet)
    public List<SkillDemand> MostWantedSkills { get; set; } = [];

    // Students who offered the most accepted hours
    public List<HelperStat> TopHelpers { get; set; } = [];
}

// One row of "Top helpers"
public record HelperStat(string UserId, string UserName, int Hours, int PledgeCount);

// One row of "Most wanted skills": a skill and how many open projects still need it
public record SkillDemand(int SkillId, string Name, int ProjectCount);
