using TaskFlow.Web.ViewModels.Admin;

namespace TaskFlow.Services.Interfaces;

public interface IAdminService
{
    Task<AdminDashboardViewModel> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AdminUserListViewModel>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AdminProjectListViewModel>> GetProjectsAsync(CancellationToken cancellationToken = default);
}
