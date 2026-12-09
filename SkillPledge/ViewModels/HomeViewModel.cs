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
}
