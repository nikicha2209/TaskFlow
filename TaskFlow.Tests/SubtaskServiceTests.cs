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
public class SubtaskServiceTests
{
    private TaskFlowTestData data = null!;
    private Mock<ITaskRepository> taskRepository = null!;
    private Mock<ISubtaskRepository> subtaskRepository = null!;
    private Mock<IActivityLogService> activityLogService = null!;
    private SubtaskService service = null!;

    [SetUp]
    public void SetUp()
    {
        data = TestDataFactory.Create();
        taskRepository = new Mock<ITaskRepository>(MockBehavior.Strict);
        subtaskRepository = new Mock<ISubtaskRepository>(MockBehavior.Strict);
        activityLogService = new Mock<IActivityLogService>(MockBehavior.Strict);
        taskRepository.Setup(repository => repository.GetAllAttached()).Returns(new[] { data.OpenTask }.ToList().BuildMock());
        subtaskRepository.Setup(repository => repository.GetAllAttached()).Returns(data.Subtasks.ToList().BuildMock());
        subtaskRepository.Setup(repository => repository.AddAsync(It.IsAny<Subtask>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        subtaskRepository.Setup(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        activityLogService.Setup(log => log.LogAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<string?>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        service = new SubtaskService(taskRepository.Object, subtaskRepository.Object, activityLogService.Object);
    }

    [Test]
    public async Task AddAsync_TrimsSubtaskAndLogsActivity()
    {
        Subtask? addedSubtask = null;
        subtaskRepository.Setup(repository => repository.AddAsync(It.IsAny<Subtask>(), It.IsAny<CancellationToken>()))
            .Callback<Subtask, CancellationToken>((subtask, _) => addedSubtask = subtask).Returns(Task.CompletedTask);

        bool result = await service.AddAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Member.Id,
            new SubtaskCreateInputModel { Title = "  Prepare tests  " });

        Assert.That(result, Is.True);
        Assert.That(addedSubtask!.Title, Is.EqualTo("Prepare tests"));
        Assert.That(addedSubtask.TaskItemId, Is.EqualTo(data.OpenTask.Id));
        activityLogService.Verify(log => log.LogAsync(data.Project.Id, data.Member.Id, "Added a subtask", "Prepare tests",
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task AddAsync_ReturnsFalseForBlankTitleOrNonMember()
    {
        var blank = await service.AddAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Member.Id,
            new SubtaskCreateInputModel { Title = " " });
        var outsider = await service.AddAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Outsider.Id,
            new SubtaskCreateInputModel { Title = "Prepare tests" });

        Assert.That(blank, Is.False);
        Assert.That(outsider, Is.False);
        subtaskRepository.Verify(repository => repository.AddAsync(It.IsAny<Subtask>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task SetCompletionAsync_ChangesCompletionAndWritesActivity()
    {
        bool result = await service.SetCompletionAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id,
            data.Subtasks.First().Id, data.Member.Id, true);

        Assert.That(result, Is.True);
        Assert.That(data.Subtasks.First().IsCompleted, Is.True);
        activityLogService.Verify(log => log.LogAsync(data.Project.Id, data.Member.Id, "Completed a subtask",
            data.Subtasks.First().Title, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task DeleteAsync_RemovesSubtaskForProjectMember()
    {
        var subtask = data.Subtasks.First();
        subtaskRepository.Setup(repository => repository.Remove(subtask));

        bool result = await service.DeleteAsync(
            data.Team.Id, data.Project.Id, data.OpenTask.Id, subtask.Id, data.Member.Id);

        Assert.That(result, Is.True);
        subtaskRepository.Verify(repository => repository.Remove(subtask), Times.Once);
        subtaskRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
