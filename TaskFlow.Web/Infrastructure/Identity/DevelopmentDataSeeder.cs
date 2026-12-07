using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Data.Models;
using TaskFlow.Data.Models.Enums;

namespace TaskFlow.Web.Infrastructure.Identity;

public static class DevelopmentDataSeeder
{
    private const string DemoOwnerEmail = "maria@taskflow.local";
    private const string DemoTeamName = "Product team";
    private const string DemoProjectName = "Website refresh";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();

        ApplicationUser? owner = await userManager.FindByEmailAsync(DemoOwnerEmail);
        if (owner is null)
        {
            throw new InvalidOperationException($"Development user '{DemoOwnerEmail}' was not seeded.");
        }

        bool demoTeamExists = await dbContext.Teams
            .AnyAsync(team => team.OwnerId == owner.Id && team.Name == DemoTeamName);

        if (demoTeamExists)
        {
            return;
        }

        var team = new Team
        {
            Name = DemoTeamName,
            Description = "A sample workspace for trying the main TaskFlow features.",
            OwnerId = owner.Id,
            Owner = owner,
            Members =
            [
                new TeamMember
                {
                    UserId = owner.Id,
                    User = owner,
                    Role = TeamRole.Owner
                }
            ]
        };

        var project = new Project
        {
            Name = DemoProjectName,
            Description = "Plan and track improvements to the TaskFlow website.",
            Deadline = DateTime.UtcNow.Date.AddDays(30),
            Team = team,
            OwnerId = owner.Id,
            Owner = owner,
            Members =
            [
                new ProjectMember
                {
                    UserId = owner.Id,
                    User = owner
                }
            ]
        };

        (string Title, TaskItemStatus Status, TaskPriority Priority)[] taskDefinitions =
        [
            ("Prepare the project brief", TaskItemStatus.ToDo, TaskPriority.High),
            ("Review the current navigation", TaskItemStatus.InProgress, TaskPriority.Medium),
            ("Draft the updated landing page", TaskItemStatus.ToDo, TaskPriority.Medium),
            ("Check the mobile layout", TaskItemStatus.InReview, TaskPriority.High),
            ("Update the project documentation", TaskItemStatus.ToDo, TaskPriority.Low),
            ("Review accessibility labels", TaskItemStatus.InProgress, TaskPriority.Medium),
            ("Prepare a release checklist", TaskItemStatus.ToDo, TaskPriority.Critical)
        ];

        var tasks = taskDefinitions.Select(definition => new TaskItem
        {
            Title = definition.Title,
            Description = "Sample task created for the development environment.",
            Status = definition.Status,
            Priority = definition.Priority,
            Project = project,
            CreatedById = owner.Id,
            CreatedBy = owner
        }).ToArray();

        tasks[0].Subtasks =
        [
            new Subtask { Title = "Collect requirements", TaskItem = tasks[0] },
            new Subtask { Title = "Share the draft with the team", TaskItem = tasks[0] }
        ];
        tasks[0].Comments =
        [
            new Comment
            {
                Content = "Please add the mobile requirements to the brief.",
                TaskItem = tasks[0],
                AuthorId = owner.Id,
                Author = owner
            }
        ];

        project.Tasks = tasks;
        team.Projects = [project];
        dbContext.Teams.Add(team);
        dbContext.ActivityLogs.Add(new ActivityLog
        {
            Action = "Created project",
            Details = project.Name,
            Project = project,
            UserId = owner.Id,
            User = owner
        });

        await dbContext.SaveChangesAsync();
    }
}
