using MockQueryable;
using Moq;
using TaskFlow.Data.Models;
using TaskFlow.Data.Models.Enums;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services;
using TaskFlow.Services.Interfaces;
using TaskFlow.Tests.TestSupport;
using TaskFlow.Web.ViewModels.Projects;

namespace TaskFlow.Tests;

[TestFixture]
public class ProjectServiceTests
{
    private TaskFlowTestData data = null!;
    private Mock<IProjectRepository> projectRepository = null!;
    private Mock<ITeamRepository> teamRepository = null!;
    private Mock<IActivityLogRepository> activityLogRepository = null!;
    private Mock<IActivityLogService> activityLogService = null!;
    private ProjectService service = null!;

    [SetUp]
    public void SetUp()
    {
        data = TestDataFactory.Create();
        projectRepository = new Mock<IProjectRepository>(MockBehavior.Strict);
        teamRepository = new Mock<ITeamRepository>(MockBehavior.Strict);
        activityLogRepository = new Mock<IActivityLogRepository>(MockBehavior.Strict);
        activityLogService = new Mock<IActivityLogService>(MockBehavior.Strict);
        projectRepository.Setup(repository => repository.GetAllAttached()).Returns(new[] { data.Project }.ToList().BuildMock());
        projectRepository.Setup(repository => repository.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
            .Callback<Project, CancellationToken>((project, _) => project.Id = 2).Returns(Task.CompletedTask);
        projectRepository.Setup(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        teamRepository.Setup(repository => repository.GetAllAttached()).Returns(new[] { data.Team }.ToList().BuildMock());
        activityLogRepository.Setup(repository => repository.GetAllAttached())
            .Returns(new List<ActivityLog>().BuildMock());
        activityLogService.Setup(log => log.LogAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<string?>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        service = new ProjectService(projectRepository.Object, teamRepository.Object, activityLogRepository.Object, activityLogService.Object);
    }

    [Test]
    public async Task GetTeamProjectsAsync_ReturnsTeamProjectsForMember()
    {
        var result = await service.GetTeamProjectsAsync(data.Team.Id, data.Member.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.TeamName, Is.EqualTo(data.Team.Name));
        Assert.That(result.CanCreateProjects, Is.False);
        Assert.That(result.Projects.Single().Name, Is.EqualTo(data.Project.Name));
    }

    [Test]
    public async Task GetTeamProjectsAsync_ReturnsNullForNonMember()
    {
        var result = await service.GetTeamProjectsAsync(data.Team.Id, data.Outsider.Id);

        Assert.That(result, Is.Null);
    }

    [TestCase(TeamRole.Owner, true)]
    [TestCase(TeamRole.Manager, true)]
    [TestCase(TeamRole.Member, false)]
    public async Task CanManageProjectsAsync_DependsOnTeamRole(TeamRole role, bool expected)
    {
        var membership = data.Team.Members.Single(member => member.UserId == data.Member.Id);
        membership.Role = role;

        var result = await service.CanManageProjectsAsync(data.Team.Id, data.Member.Id);

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public async Task CreateProjectAsync_CopiesTeamMembersAndLogsCreation()
    {
        Project? addedProject = null;
        projectRepository.Setup(repository => repository.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()))
            .Callback<Project, CancellationToken>((project, _) =>
            {
                project.Id = 2;
                addedProject = project;
            }).Returns(Task.CompletedTask);

        int? id = await service.CreateProjectAsync(data.Team.Id, data.Owner.Id,
            new ProjectCreateInputModel { Name = "  New project  ", Description = "  Description  " });

        Assert.That(id, Is.EqualTo(2));
        Assert.That(addedProject!.Name, Is.EqualTo("New project"));
        Assert.That(addedProject.Description, Is.EqualTo("Description"));
        Assert.That(addedProject.Members.Select(member => member.UserId),
            Is.EquivalentTo(data.Team.Members.Select(member => member.UserId)));
        activityLogService.Verify(log => log.LogAsync(2, data.Owner.Id, "Created project", "New project",
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
