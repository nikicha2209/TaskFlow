using MockQueryable;
using Moq;
using TaskFlow.Data.Models;
using TaskFlow.Data.Models.Enums;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services;
using TaskFlow.Tests.TestSupport;

namespace TaskFlow.Tests;

[TestFixture]
public class AdminServiceTests
{
    private TaskFlowTestData data = null!;
    private Mock<Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>> userManager = null!;
    private Mock<ITeamRepository> teamRepository = null!;
    private Mock<IProjectRepository> projectRepository = null!;
    private Mock<ITaskRepository> taskRepository = null!;
    private AdminService service = null!;

    [SetUp]
    public void SetUp()
    {
        data = TestDataFactory.Create();
        userManager = UserManagerMock.Create();
        teamRepository = new Mock<ITeamRepository>(MockBehavior.Strict);
        projectRepository = new Mock<IProjectRepository>(MockBehavior.Strict);
        taskRepository = new Mock<ITaskRepository>(MockBehavior.Strict);
        userManager.Setup(manager => manager.Users).Returns(new[] { data.Owner, data.Member, data.Manager }.ToList().BuildMock());
        teamRepository.Setup(repository => repository.GetAllAttached()).Returns(new[] { data.Team }.ToList().BuildMock());
        projectRepository.Setup(repository => repository.GetAllAttached()).Returns(new[] { data.Project }.ToList().BuildMock());
        taskRepository.Setup(repository => repository.GetAllAttached())
            .Returns(new[] { data.OpenTask, data.CompletedTask }.ToList().BuildMock());
        service = new AdminService(userManager.Object, teamRepository.Object, projectRepository.Object, taskRepository.Object);
    }

    [Test]
    public async Task GetDashboardAsync_ReturnsCountsAndOpenTaskCount()
    {
        var result = await service.GetDashboardAsync();

        Assert.That(result.UserCount, Is.EqualTo(3));
        Assert.That(result.TeamCount, Is.EqualTo(1));
        Assert.That(result.ProjectCount, Is.EqualTo(1));
        Assert.That(result.TaskCount, Is.EqualTo(2));
        Assert.That(result.OpenTaskCount, Is.EqualTo(1));
    }

    [Test]
    public async Task GetUsersAsync_ReturnsUsersSortedByLastThenFirstName()
    {
        var users = await service.GetUsersAsync();

        Assert.That(users.Select(user => user.Name), Is.EqualTo(new[] { "Milan Manager", "Mira Member", "Olivia Owner" }));
    }

    [Test]
    public async Task GetProjectsAsync_ReturnsRelatedTeamOwnerAndTaskCount()
    {
        var projects = await service.GetProjectsAsync();

        var project = projects.Single();
        Assert.That(project.Name, Is.EqualTo(data.Project.Name));
        Assert.That(project.TeamName, Is.EqualTo(data.Team.Name));
        Assert.That(project.OwnerName, Is.EqualTo("Olivia Owner"));
        Assert.That(project.TaskCount, Is.EqualTo(2));
    }
}
