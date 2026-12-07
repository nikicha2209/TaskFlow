using MockQueryable;
using Moq;
using TaskFlow.Data.Models;
using TaskFlow.Data.Models.Enums;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services;
using TaskFlow.Services.Interfaces;
using TaskFlow.Tests.TestSupport;
using TaskFlow.Web.ViewModels.Teams;

namespace TaskFlow.Tests;

[TestFixture]
public class TeamServiceTests
{
    private TaskFlowTestData data = null!;
    private Mock<ITeamRepository> teamRepository = null!;
    private Mock<Microsoft.AspNetCore.Identity.UserManager<ApplicationUser>> userManager = null!;
    private TeamService service = null!;

    [SetUp]
    public void SetUp()
    {
        data = TestDataFactory.Create();
        teamRepository = new Mock<ITeamRepository>(MockBehavior.Strict);
        userManager = UserManagerMock.Create();
        teamRepository.Setup(repository => repository.GetAllAttached())
            .Returns(new[] { data.Team }.ToList().BuildMock());
        teamRepository.Setup(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        teamRepository.Setup(repository => repository.AddAsync(It.IsAny<Team>(), It.IsAny<CancellationToken>()))
            .Callback<Team, CancellationToken>((team, _) => team.Id = 2)
            .Returns(Task.CompletedTask);
        service = new TeamService(teamRepository.Object, userManager.Object);
    }

    [Test]
    public async Task CreateTeamAsync_TrimsValuesAndAddsOwnerMembership()
    {
        Team? addedTeam = null;
        teamRepository.Setup(repository => repository.AddAsync(It.IsAny<Team>(), It.IsAny<CancellationToken>()))
            .Callback<Team, CancellationToken>((team, _) =>
            {
                team.Id = 2;
                addedTeam = team;
            })
            .Returns(Task.CompletedTask);

        int id = await service.CreateTeamAsync(
            new TeamCreateInputModel { Name = "  New team  ", Description = "  Team notes  " }, data.Owner.Id);

        Assert.That(id, Is.EqualTo(2));
        Assert.That(addedTeam!.Name, Is.EqualTo("New team"));
        Assert.That(addedTeam.Description, Is.EqualTo("Team notes"));
        Assert.That(addedTeam.OwnerId, Is.EqualTo(data.Owner.Id));
        Assert.That(addedTeam.Members.Single().Role, Is.EqualTo(TeamRole.Owner));
    }

    [Test]
    public async Task CreateTeamAsync_ConvertsBlankDescriptionToNull()
    {
        Team? addedTeam = null;
        teamRepository.Setup(repository => repository.AddAsync(It.IsAny<Team>(), It.IsAny<CancellationToken>()))
            .Callback<Team, CancellationToken>((team, _) => addedTeam = team)
            .Returns(Task.CompletedTask);

        await service.CreateTeamAsync(new TeamCreateInputModel { Name = "New team", Description = "  " }, data.Owner.Id);

        Assert.That(addedTeam!.Description, Is.Null);
    }

    [Test]
    public void CreateTeamAsync_ThrowsWhenNameIsBlank()
    {
        Assert.ThrowsAsync<ArgumentException>(() => service.CreateTeamAsync(
            new TeamCreateInputModel { Name = "  " }, data.Owner.Id));
    }

    [Test]
    public async Task GetMyTeamsAsync_ReturnsTeamWithRoleAndMemberCount()
    {
        var result = await service.GetMyTeamsAsync(data.Member.Id);

        Assert.That(result.Teams, Has.Count.EqualTo(1));
        Assert.That(result.Teams.Single().Role, Is.EqualTo(TeamRole.Member));
        Assert.That(result.Teams.Single().MemberCount, Is.EqualTo(3));
    }

    [Test]
    public void GetMyTeamsAsync_ThrowsWhenUserIdIsBlank()
    {
        Assert.ThrowsAsync<ArgumentException>(() => service.GetMyTeamsAsync(" "));
    }

    [Test]
    public async Task GetMembersAsync_ReturnsNullForNonMember()
    {
        var result = await service.GetMembersAsync(data.Team.Id, data.Outsider.Id);

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetMembersAsync_AllowsManagementOnlyForOwnerOrManager()
    {
        var ownerResult = await service.GetMembersAsync(data.Team.Id, data.Owner.Id);
        var memberResult = await service.GetMembersAsync(data.Team.Id, data.Member.Id);

        Assert.That(ownerResult!.CanManageMembers, Is.True);
        Assert.That(ownerResult.Members, Has.Count.EqualTo(3));
        Assert.That(memberResult!.CanManageMembers, Is.False);
    }

    [Test]
    public async Task AddMemberAsync_AddsRegisteredUserForManager()
    {
        userManager.Setup(manager => manager.FindByEmailAsync(data.Outsider.Email!)).ReturnsAsync(data.Outsider);

        var result = await service.AddMemberAsync(data.Team.Id, data.Manager.Id,
            new AddTeamMemberInputModel { Email = $" {data.Outsider.Email} " });

        Assert.That(result, Is.EqualTo(AddTeamMemberResult.Added));
        Assert.That(data.Team.Members.Any(member => member.UserId == data.Outsider.Id), Is.True);
        teamRepository.Verify(repository => repository.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task AddMemberAsync_ReturnsAlreadyMemberForExistingUser()
    {
        userManager.Setup(manager => manager.FindByEmailAsync(data.Member.Email!)).ReturnsAsync(data.Member);

        var result = await service.AddMemberAsync(data.Team.Id, data.Owner.Id,
            new AddTeamMemberInputModel { Email = data.Member.Email! });

        Assert.That(result, Is.EqualTo(AddTeamMemberResult.AlreadyMember));
    }

    [Test]
    public async Task AddMemberAsync_ReturnsUserNotFoundWhenEmailDoesNotExist()
    {
        userManager.Setup(manager => manager.FindByEmailAsync("missing@taskflow.test")).ReturnsAsync((ApplicationUser?)null);

        var result = await service.AddMemberAsync(data.Team.Id, data.Owner.Id,
            new AddTeamMemberInputModel { Email = "missing@taskflow.test" });

        Assert.That(result, Is.EqualTo(AddTeamMemberResult.UserNotFound));
    }

    [Test]
    public async Task AddMemberAsync_DeniesRegularMember()
    {
        var result = await service.AddMemberAsync(data.Team.Id, data.Member.Id,
            new AddTeamMemberInputModel { Email = data.Outsider.Email! });

        Assert.That(result, Is.EqualTo(AddTeamMemberResult.TeamNotFoundOrForbidden));
        userManager.Verify(manager => manager.FindByEmailAsync(It.IsAny<string>()), Times.Never);
    }
}
