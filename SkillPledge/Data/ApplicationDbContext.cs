using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Project> Projects { get; set; }

        public DbSet<Skill> Skills { get; set; }

        public DbSet<Pledge> Pledges { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Project>(entity =>
            {
                entity.Property(project => project.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20)
                    .HasDefaultValue(ProjectStatus.Open);

                entity.Property(project => project.Deadline)
                    .HasColumnType("date");

                entity.HasOne(project => project.Owner)
                    .WithMany()
                    .HasForeignKey(project => project.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(project => project.SkillsNeeded)
                    .WithMany(skill => skill.Projects)
                    .UsingEntity<Dictionary<string, object>>(
                        "ProjectSkills",
                        projectSkill => projectSkill
                            .HasOne<Skill>()
                            .WithMany()
                            .HasForeignKey("SkillId")
                            .OnDelete(DeleteBehavior.Restrict),
                        projectSkill => projectSkill
                            .HasOne<Project>()
                            .WithMany()
                            .HasForeignKey("ProjectId")
                            .OnDelete(DeleteBehavior.Cascade),
                        projectSkill => projectSkill
                            .HasKey("ProjectId", "SkillId"));
            });

            builder.Entity<Skill>()
                .HasIndex(skill => skill.Name)
                .IsUnique();

            builder.Entity<Pledge>(entity =>
            {
                entity.HasOne(pledge => pledge.Project)
                    .WithMany(project => project.Pledges)
                    .HasForeignKey(pledge => pledge.ProjectId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(pledge => pledge.User)
                    .WithMany()
                    .HasForeignKey(pledge => pledge.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(pledge => pledge.Skill)
                    .WithMany()
                    .HasForeignKey(pledge => pledge.SkillId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
