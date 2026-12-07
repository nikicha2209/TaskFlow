using TaskFlow.Web.ViewModels.Projects;
using TaskFlow.Data.Models.Enums;

namespace TaskFlow.Services.Interfaces;

public interface IProjectService
{
    Task<ProjectIndexViewModel?> GetTeamProjectsAsync(
        int teamId,
        string userId,
        int page = 1,
        CancellationToken cancellationToken = default);

    Task<ProjectDetailsViewModel?> GetProjectDetailsAsync(
        int teamId,
        int projectId,
        string userId,
        TaskItemStatus? status = null,
        TaskPriority? priority = null,
        int page = 1,
        CancellationToken cancellationToken = default);

    Task<bool> CanManageProjectsAsync(
        int teamId,
        string userId,
        CancellationToken cancellationToken = default);

    Task<int?> CreateProjectAsync(
        int teamId,
        string ownerId,
        ProjectCreateInputModel inputModel,
        CancellationToken cancellationToken = default);
}
