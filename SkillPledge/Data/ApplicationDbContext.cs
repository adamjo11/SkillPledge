using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<Pledge> Pledges => Set<Pledge>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Identity tables first
            base.OnModelCreating(builder);

            builder.Entity<Project>(project =>
            {
                // Store the enum as readable text (Open, InProgress, Completed)
                project.Property(p => p.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20);

                // A user who owns projects cannot be deleted
                project.HasOne(p => p.Owner)
                    .WithMany()
                    .HasForeignKey(p => p.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Many-to-many Project–Skill through the table ProjectSkills
                project.HasMany(p => p.SkillsNeeded)
                    .WithMany(s => s.Projects)
                    .UsingEntity<Dictionary<string, object>>(
                        "ProjectSkills",
                        right => right.HasOne<Skill>().WithMany().HasForeignKey("SkillId")
                            .OnDelete(DeleteBehavior.Restrict),
                        left => left.HasOne<Project>().WithMany().HasForeignKey("ProjectId")
                            .OnDelete(DeleteBehavior.Cascade),
                        join => join.HasKey("ProjectId", "SkillId"));
            });

            builder.Entity<Skill>()
                .HasIndex(s => s.Name)
                .IsUnique();

            builder.Entity<Pledge>(pledge =>
            {
                // Delete a project -> its pledges are deleted
                pledge.HasOne(p => p.Project)
                    .WithMany(p => p.Pledges)
                    .HasForeignKey(p => p.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Users and skills in use cannot be deleted
                pledge.HasOne(p => p.User)
                    .WithMany()
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                pledge.HasOne(p => p.Skill)
                    .WithMany()
                    .HasForeignKey(p => p.SkillId)
                    .OnDelete(DeleteBehavior.Restrict);

                pledge.ToTable(t => t.HasCheckConstraint("CK_Pledges_Hours", "[Hours] BETWEEN 1 AND 200"));
            });
        }
    }
}
