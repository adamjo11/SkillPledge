using SkillPledge.Models;

namespace SkillPledge.ViewModels;

// Projects list with the search text and skill filter
public class ProjectIndexViewModel
{
    public List<Project> Projects { get; set; } = [];
    public string? Search { get; set; }
    public int? SkillId { get; set; }
    public List<Skill> Skills { get; set; } = [];
}
