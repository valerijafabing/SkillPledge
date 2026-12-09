using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            await context.Database.MigrateAsync();

            var isEmpty = !await context.Users.AnyAsync()
                && !await context.Projects.AnyAsync()
                && !await context.Skills.AnyAsync()
                && !await context.Pledges.AnyAsync();

            const string demoPassword = "Demo!2026";
            var demoEmails = new[]
            {
                "maya.student@example.com",
                "leo.student@example.com"
            };

            if (!isEmpty)
            {
                foreach (var email in demoEmails)
                {
                    var user = await userManager.FindByEmailAsync(email);
                    if (user is null || await userManager.HasPasswordAsync(user))
                    {
                        continue;
                    }

                    var result = await userManager.AddPasswordAsync(user, demoPassword);
                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Could not add password for demo user {email}: {string.Join(", ", result.Errors.Select(error => error.Description))}");
                    }
                }

                return;
            }

            var demoUsers = new[]
            {
                new IdentityUser
                {
                    UserName = demoEmails[0],
                    Email = demoEmails[0],
                    EmailConfirmed = true
                },
                new IdentityUser
                {
                    UserName = demoEmails[1],
                    Email = demoEmails[1],
                    EmailConfirmed = true
                }
            };

            foreach (var user in demoUsers)
            {
                var result = await userManager.CreateAsync(user, demoPassword);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create demo user: {string.Join(", ", result.Errors.Select(error => error.Description))}");
                }
            }

            var skills = new List<Skill>
            {
                new() { Name = "Marketing" },
                new() { Name = "Business plan" },
                new() { Name = "Graphic design" },
                new() { Name = "UX design" },
                new() { Name = "Web development" },
                new() { Name = "Mobile development" },
                new() { Name = "Data analysis" },
                new() { Name = "Financial planning" },
                new() { Name = "Legal advice" },
                new() { Name = "Social media" },
                new() { Name = "Photography & video" },
                new() { Name = "Copywriting" }
            };

            context.Skills.AddRange(skills);

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var projects = new List<Project>
            {
                new()
                {
                    Title = "Campus Food Waste Tracker",
                    Description = "An environmental science project that maps surplus meals from campus cafés and connects them with student groups that can redistribute them.",
                    Deadline = today.AddDays(50),
                    Status = ProjectStatus.Open,
                    Owner = demoUsers[0],
                    SkillsNeeded = [skills[4], skills[6], skills[9]],
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new()
                {
                    Title = "Accessible Museum Guide",
                    Description = "A mobile guide co-designed with arts and accessibility students to make local museum collections easier to explore through audio and clear visual navigation.",
                    Deadline = today.AddDays(75),
                    Status = ProjectStatus.InProgress,
                    Owner = demoUsers[1],
                    SkillsNeeded = [skills[3], skills[5], skills[10]],
                    CreatedAt = DateTime.UtcNow.AddDays(-3)
                },
                new()
                {
                    Title = "Student Financial Wellbeing Hub",
                    Description = "A practical economics initiative that turns budgeting research into short workshops, visual resources, and a student-friendly planning toolkit.",
                    Deadline = today.AddDays(90),
                    Status = ProjectStatus.Open,
                    Owner = demoUsers[0],
                    SkillsNeeded = [skills[1], skills[7], skills[8], skills[11]],
                    CreatedAt = DateTime.UtcNow.AddDays(-7)
                },
                new()
                {
                    Title = "Community Health Campaign",
                    Description = "A public health campaign helping first-year students recognise common signs of burnout and discover free campus support through an evidence-based outreach kit.",
                    Deadline = today.AddDays(-10),
                    Status = ProjectStatus.Completed,
                    Owner = demoUsers[1],
                    SkillsNeeded = [skills[0], skills[2], skills[11]],
                    CreatedAt = DateTime.UtcNow.AddDays(-35)
                }
            };

            projects[0].Pledges.Add(new Pledge
            {
                User = demoUsers[1],
                Skill = skills[4],
                Hours = 18,
                Message = "I can build the first interactive dashboard and connect it to sample data.",
                CreatedAt = DateTime.UtcNow.AddHours(-18)
            });

            projects[1].Pledges.Add(new Pledge
            {
                User = demoUsers[0],
                Skill = skills[3],
                Hours = 12,
                Message = "I can help run usability sessions and refine the guide prototype.",
                CreatedAt = DateTime.UtcNow.AddHours(-7)
            });

            context.Projects.AddRange(projects);
            await context.SaveChangesAsync();
        }
    }
}
