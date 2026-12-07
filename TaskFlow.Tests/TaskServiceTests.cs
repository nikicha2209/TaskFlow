using MockQueryable;
using Moq;
using TaskFlow.Data.Models;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services;
using TaskFlow.Services.Interfaces;
using TaskFlow.Tests.TestSupport;
using TaskFlow.Web.ViewModels.Tasks;

namespace TaskFlow.Tests;

[TestFixture]
public class TaskServiceTests
{
    private TaskFlowTestData data = null!;
    private Mock<IProjectRepository> projectRepository = null!;
    private Mock<ITaskRepository> taskRepository = null!;
    private Mock<IActivityLogService> activityLogService = null!;
    private TaskService service = null!;

    [SetUp]
    public void SetUp()
    {
        data = TestDataFactory.Create();
        projectRepository = new Mock<IProjectRepository>(MockBehavior.Strict);
        taskRepository = new Mock<ITaskRepository>(MockBehavior.Strict);
        activityLogService = new Mock<IActivityLogService>(MockBehavior.Strict);
        projectRepository.Setup(repository => repository.GetAllAttached()).Returns(new[] { data.Project }.ToList().BuildMock());
        taskRepository.Setup(repository => repository.GetAllAttached())
            .Returns(new[] { data.OpenTask, data.CompletedTask }.ToList().BuildMock());
        taskRepository.Setup(repository => repository.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .Callback<TaskItem, CancellationToken>((task, _) => task.Id = 3).Returns(Task.CompletedTask);
        taskRepository.Setup(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        activityLogService.Setup(log => log.LogAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<string?>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        service = new TaskService(projectRepository.Object, taskRepository.Object, activityLogService.Object);
    }

    [Test]
    public async Task CanAccessProject_ReturnsTrueOnlyForTeamMembers()
    {
        Assert.That(await service.CanAccessProjectAsync(data.Team.Id, data.Project.Id, data.Member.Id), Is.True);
        Assert.That(await service.CanAccessProjectAsync(data.Team.Id, data.Project.Id, data.Outsider.Id), Is.False);
    }

    [Test]
    public async Task GetAssignableMembersAsync_ReturnsTeamMembersInNameOrder()
    {
        var members = await service.GetAssignableMembersAsync(data.Team.Id, data.Project.Id, data.Member.Id);

        Assert.That(members.Select(member => member.DisplayName),
            Is.EqualTo(new[] { "Milan Manager", "Mira Member", "Olivia Owner" }));
    }

    [Test]
    public async Task CreateTaskAsync_TrimsValuesAndLogsCreation()
    {
        TaskItem? addedTask = null;
        taskRepository.Setup(repository => repository.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .Callback<TaskItem, CancellationToken>((task, _) =>
            {
                task.Id = 3;
                addedTask = task;
            }).Returns(Task.CompletedTask);

        int? id = await service.CreateTaskAsync(data.Team.Id, data.Project.Id, data.Member.Id,
            new TaskCreateInputModel { Title = "  New task  ", Description = "  Details  ", AssigneeId = data.Owner.Id });

        Assert.That(id, Is.EqualTo(3));
        Assert.That(addedTask!.Title, Is.EqualTo("New task"));
        Assert.That(addedTask.Description, Is.EqualTo("Details"));
        Assert.That(addedTask.AssigneeId, Is.EqualTo(data.Owner.Id));
        activityLogService.Verify(log => log.LogAsync(data.Project.Id, data.Member.Id, "Created task", "New task",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task CreateTaskAsync_ReturnsNullWhenAssigneeIsNotInTeam()
    {
        var id = await service.CreateTaskAsync(data.Team.Id, data.Project.Id, data.Member.Id,
            new TaskCreateInputModel { Title = "New task", AssigneeId = data.Outsider.Id });

        Assert.That(id, Is.Null);
        taskRepository.Verify(repository => repository.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public void CreateTaskAsync_ThrowsWhenTitleIsBlank()
    {
        Assert.ThrowsAsync<ArgumentException>(() => service.CreateTaskAsync(data.Team.Id, data.Project.Id, data.Member.Id,
            new TaskCreateInputModel { Title = " " }));
    }

    [Test]
    public async Task GetTaskForEditAsync_ReturnsTaskForMemberAndNullForNonMember()
    {
        var result = await service.GetTaskForEditAsync(
            data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Member.Id);
        var forbidden = await service.GetTaskForEditAsync(
            data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Outsider.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Title, Is.EqualTo(data.OpenTask.Title));
        Assert.That(result.AssigneeId, Is.EqualTo(data.Member.Id));
        Assert.That(forbidden, Is.Null);
    }

    [Test]
    public async Task CanDeleteTask_AllowsCreatorAndManagersButNotRegularMembers()
    {
        Assert.That(await service.CanDeleteTaskAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Owner.Id), Is.True);
        Assert.That(await service.CanDeleteTaskAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Manager.Id), Is.True);
        Assert.That(await service.CanDeleteTaskAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Member.Id), Is.False);
        Assert.That(await service.CanDeleteTaskAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Outsider.Id), Is.False);
    }

}
