using TaskFlow.Data.Models;
using TaskFlow.Data.Models.Enums;

namespace TaskFlow.Tests.TestSupport;

internal sealed class TaskFlowTestData
{
    public required ApplicationUser Owner { get; init; }

    public required ApplicationUser Manager { get; init; }

    public required ApplicationUser Member { get; init; }

    public required ApplicationUser Outsider { get; init; }

    public required Team Team { get; init; }

    public required Project Project { get; init; }

    public required TaskItem OpenTask { get; init; }

    public required TaskItem CompletedTask { get; init; }

    public required IReadOnlyCollection<Subtask> Subtasks { get; init; }

    public required Comment InitialComment { get; init; }
}

internal static class TestDataFactory
{
    public static TaskFlowTestData Create()
    {
        var owner = CreateUser("owner", "owner@taskflow.test", "Olivia", "Owner");
        var manager = CreateUser("manager", "manager@taskflow.test", "Milan", "Manager");
        var member = CreateUser("member", "member@taskflow.test", "Mira", "Member");
        var outsider = CreateUser("outsider", "outsider@taskflow.test", "Oscar", "Outside");

        var team = new Team
        {
            Id = 1,
            Name = "Alpha team",
            OwnerId = owner.Id,
            Owner = owner,
            Members =
            [
                new TeamMember { TeamId = 1, UserId = owner.Id, User = owner, Role = TeamRole.Owner },
                new TeamMember { TeamId = 1, UserId = manager.Id, User = manager, Role = TeamRole.Manager },
                new TeamMember { TeamId = 1, UserId = member.Id, User = member, Role = TeamRole.Member }
            ]
        };

        var project = new Project
        {
            Id = 1,
            Name = "Website refresh",
            Description = "Project description",
            TeamId = team.Id,
            Team = team,
            OwnerId = owner.Id,
            Owner = owner,
            Members =
            [
                new ProjectMember { ProjectId = 1, UserId = owner.Id, User = owner },
                new ProjectMember { ProjectId = 1, UserId = manager.Id, User = manager },
                new ProjectMember { ProjectId = 1, UserId = member.Id, User = member }
            ]
        };

        var openTask = new TaskItem
        {
            Id = 1,
            Title = "Build dashboard",
            Description = "Dashboard details",
            Status = TaskItemStatus.InProgress,
            Priority = TaskPriority.High,
            ProjectId = project.Id,
            Project = project,
            CreatedById = owner.Id,
            CreatedBy = owner,
            AssigneeId = member.Id,
            Assignee = member
        };

        var completedTask = new TaskItem
        {
            Id = 2,
            Title = "Write documentation",
            Status = TaskItemStatus.Completed,
            Priority = TaskPriority.Low,
            ProjectId = project.Id,
            Project = project,
            CreatedById = manager.Id,
            CreatedBy = manager
        };

        project.Tasks = [openTask, completedTask];

        var subtasks = new List<Subtask>
        {
            new() { Id = 1, TaskItemId = openTask.Id, TaskItem = openTask, Title = "Prepare layout" },
            new() { Id = 2, TaskItemId = openTask.Id, TaskItem = openTask, Title = "Review layout", IsCompleted = true }
        };
        openTask.Subtasks = subtasks;

        var initialComment = new Comment
        {
            Id = 1,
            TaskItemId = openTask.Id,
            TaskItem = openTask,
            AuthorId = member.Id,
            Author = member,
            Content = "Initial comment"
        };
        openTask.Comments = [initialComment];

        return new TaskFlowTestData
        {
            Owner = owner,
            Manager = manager,
            Member = member,
            Outsider = outsider,
            Team = team,
            Project = project,
            OpenTask = openTask,
            CompletedTask = completedTask,
            Subtasks = subtasks,
            InitialComment = initialComment
        };
    }

    public static ApplicationUser CreateUser(
        string id,
        string email,
        string firstName,
        string lastName)
    {
        return new ApplicationUser
        {
            Id = id,
            UserName = email,
            NormalizedUserName = email.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            FirstName = firstName,
            LastName = lastName,
            EmailConfirmed = true
        };
    }
}
