using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Data.Models;
using TaskFlow.Data.Models.Enums;
using TaskFlow.Data.Repository.Interfaces;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web.ViewModels.Admin;

namespace TaskFlow.Services;

public class AdminService(
    UserManager<ApplicationUser> userManager,
    ITeamRepository teamRepository,
    IProjectRepository projectRepository,
    ITaskRepository taskRepository) : IAdminService
{
    public async Task<AdminDashboardViewModel> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        return new AdminDashboardViewModel
        {
            UserCount = await userManager.Users.CountAsync(cancellationToken),
            TeamCount = await teamRepository.GetAllAttached().CountAsync(cancellationToken),
            ProjectCount = await projectRepository.GetAllAttached().CountAsync(cancellationToken),
            TaskCount = await taskRepository.GetAllAttached().CountAsync(cancellationToken),
            OpenTaskCount = await taskRepository.GetAllAttached()
                .CountAsync(task => task.Status != TaskItemStatus.Completed, cancellationToken)
        };
    }

    public async Task<IReadOnlyCollection<AdminUserListViewModel>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        return await userManager.Users.AsNoTracking()
            .OrderBy(user => user.LastName).ThenBy(user => user.FirstName)
            .Select(user => new AdminUserListViewModel
            {
                Name = user.FirstName + " " + user.LastName,
                Email = user.Email ?? string.Empty,
                CreatedOn = user.CreatedOn
            })
            .ToArrayAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<AdminProjectListViewModel>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        return await projectRepository.GetAllAttached().AsNoTracking()
            .OrderBy(project => project.Name)
            .Select(project => new AdminProjectListViewModel
            {
                Id = project.Id,
                TeamId = project.TeamId,
                Name = project.Name,
                TeamName = project.Team.Name,
                OwnerName = project.Owner.FirstName + " " + project.Owner.LastName,
                Deadline = project.Deadline,
                TaskCount = project.Tasks.Count
            })
            .ToArrayAsync(cancellationToken);
    }
}
