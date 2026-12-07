using Moq;
using TaskFlow.Data.Models;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services;

namespace TaskFlow.Tests;

[TestFixture]
public class ActivityLogServiceTests
{
    private Mock<IActivityLogRepository> activityLogRepository = null!;
    private ActivityLogService service = null!;

    [SetUp]
    public void SetUp()
    {
        activityLogRepository = new Mock<IActivityLogRepository>(MockBehavior.Strict);
        activityLogRepository
            .Setup(repository => repository.AddAsync(It.IsAny<ActivityLog>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        activityLogRepository
            .Setup(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        service = new ActivityLogService(activityLogRepository.Object);
    }

    [Test]
    public async Task LogAsync_SavesActivityWithProvidedValues()
    {
        ActivityLog? addedActivity = null;
        activityLogRepository
            .Setup(repository => repository.AddAsync(It.IsAny<ActivityLog>(), It.IsAny<CancellationToken>()))
            .Callback<ActivityLog, CancellationToken>((activity, _) => addedActivity = activity)
            .Returns(Task.CompletedTask);

        await service.LogAsync(12, "user-1", "Updated task", "Build dashboard");

        Assert.That(addedActivity, Is.Not.Null);
        Assert.That(addedActivity!.ProjectId, Is.EqualTo(12));
        Assert.That(addedActivity.UserId, Is.EqualTo("user-1"));
        Assert.That(addedActivity.Action, Is.EqualTo("Updated task"));
        Assert.That(addedActivity.Details, Is.EqualTo("Build dashboard"));
        activityLogRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task LogAsync_AllowsNullDetails()
    {
        ActivityLog? addedActivity = null;
        activityLogRepository
            .Setup(repository => repository.AddAsync(It.IsAny<ActivityLog>(), It.IsAny<CancellationToken>()))
            .Callback<ActivityLog, CancellationToken>((activity, _) => addedActivity = activity)
            .Returns(Task.CompletedTask);

        await service.LogAsync(12, "user-1", "Created project");

        Assert.That(addedActivity!.Details, Is.Null);
    }
}
