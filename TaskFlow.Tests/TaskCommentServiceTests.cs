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
public class TaskCommentServiceTests
{
    private TaskFlowTestData data = null!;
    private Mock<ITaskRepository> taskRepository = null!;
    private Mock<ICommentRepository> commentRepository = null!;
    private Mock<IActivityLogService> activityLogService = null!;
    private TaskCommentService service = null!;

    [SetUp]
    public void SetUp()
    {
        data = TestDataFactory.Create();
        taskRepository = new Mock<ITaskRepository>(MockBehavior.Strict);
        commentRepository = new Mock<ICommentRepository>(MockBehavior.Strict);
        activityLogService = new Mock<IActivityLogService>(MockBehavior.Strict);
        taskRepository.Setup(repository => repository.GetAllAttached()).Returns(new[] { data.OpenTask }.ToList().BuildMock());
        commentRepository.Setup(repository => repository.AddAsync(It.IsAny<Comment>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        commentRepository.Setup(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        activityLogService.Setup(log => log.LogAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<string?>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        service = new TaskCommentService(taskRepository.Object, commentRepository.Object, activityLogService.Object);
    }

    [Test]
    public async Task GetTaskDetailsAsync_ReturnsTaskCommentsAndSubtasksForMember()
    {
        var result = await service.GetTaskDetailsAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Member.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Title, Is.EqualTo(data.OpenTask.Title));
        Assert.That(result.Comments.Single().Content, Is.EqualTo(data.InitialComment.Content));
        Assert.That(result.Subtasks, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task GetTaskDetailsAsync_ReturnsNullForNonMember()
    {
        var result = await service.GetTaskDetailsAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Outsider.Id);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task AddCommentAsync_TrimsContentAndLogsActivity()
    {
        Comment? addedComment = null;
        commentRepository.Setup(repository => repository.AddAsync(It.IsAny<Comment>(), It.IsAny<CancellationToken>()))
            .Callback<Comment, CancellationToken>((comment, _) => addedComment = comment).Returns(Task.CompletedTask);

        bool result = await service.AddCommentAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Member.Id,
            new CommentCreateInputModel { Content = "  Looks good  " });

        Assert.That(result, Is.True);
        Assert.That(addedComment!.Content, Is.EqualTo("Looks good"));
        Assert.That(addedComment.AuthorId, Is.EqualTo(data.Member.Id));
        activityLogService.Verify(log => log.LogAsync(data.Project.Id, data.Member.Id, "Added a comment",
            $"Task #{data.OpenTask.Id}", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task AddCommentAsync_ReturnsFalseForBlankContentOrNonMember()
    {
        bool blank = await service.AddCommentAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Member.Id,
            new CommentCreateInputModel { Content = " " });
        bool outsider = await service.AddCommentAsync(data.Team.Id, data.Project.Id, data.OpenTask.Id, data.Outsider.Id,
            new CommentCreateInputModel { Content = "Comment" });

        Assert.That(blank, Is.False);
        Assert.That(outsider, Is.False);
        commentRepository.Verify(repository => repository.AddAsync(It.IsAny<Comment>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
