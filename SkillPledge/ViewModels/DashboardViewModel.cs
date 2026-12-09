using SkillPledge.Models;

namespace SkillPledge.ViewModels;

// "My SkillPledge": my projects and the knowledge I offered
public class DashboardViewModel
{
    public List<Project> MyProjects { get; set; } = [];
    public List<Pledge> MyPledges { get; set; } = [];

    // Hours other students offered to my projects
    public int HoursReceived => MyProjects.Sum(p => p.TotalHours());

    // Hours I offered to other projects
    public int HoursOffered => MyPledges.Sum(p => p.Hours);
}
