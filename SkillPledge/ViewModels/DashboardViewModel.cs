using SkillPledge.Models;

namespace SkillPledge.ViewModels;

// "My SkillPledge": my projects and the knowledge I offered
public class DashboardViewModel
{
    public List<Project> MyProjects { get; set; } = [];
    public List<Pledge> MyPledges { get; set; } = [];

    // Open projects of others that need skills I have offered before
    public List<Project> Recommended { get; set; } = [];

    // The skill ids I have offered somewhere (to highlight matches)
    public HashSet<int> MySkillIds { get; set; } = [];

    // Hours other students offered to my projects
    public int HoursReceived => MyProjects.Sum(p => p.TotalHours());

    // Hours I offered to other projects
    public int HoursOffered => MyPledges.Sum(p => p.Hours);
}
