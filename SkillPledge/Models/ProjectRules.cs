namespace SkillPledge.Models;

// All project rules in one place. Use them on loaded projects (in memory, not in EF queries).
// Skill and pledge rules need SkillsNeeded and Pledges to be included.
public static class ProjectRules
{
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    // The deadline day itself still counts as open
    public static bool IsDeadlinePassed(this Project project) => project.Deadline < Today;

    public static int DaysLeft(this Project project) => project.Deadline.DayNumber - Today.DayNumber;

    // Only open projects before their deadline accept pledges
    public static bool AcceptsPledges(this Project project) =>
        project.Status == ProjectStatus.Open && !project.IsDeadlinePassed();

    public static bool IsSkillCovered(this Project project, int skillId) =>
        project.Pledges.Any(p => p.SkillId == skillId);

    public static int CoveredSkillCount(this Project project) =>
        project.SkillsNeeded.Count(s => project.IsSkillCovered(s.Id));

    public static int TotalHours(this Project project) => project.Pledges.Sum(p => p.Hours);
}
