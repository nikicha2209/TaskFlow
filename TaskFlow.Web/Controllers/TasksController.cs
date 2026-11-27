using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web.ViewModels.Tasks;

namespace TaskFlow.Web.Controllers;

[Authorize]
[Route("teams/{teamId:int}/projects/{projectId:int}/tasks")]
public class TasksController(ITaskService taskService) : Controller
{
    [HttpGet("create")]
    public async Task<IActionResult> Create(
        int teamId,
        int projectId,
        CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        if (!await taskService.CanAccessProjectAsync(teamId, projectId, userId, cancellationToken))
        {
            return NotFound();
        }

        await PopulateViewDataAsync(teamId, projectId, userId, null, cancellationToken);
        return View(new TaskCreateInputModel());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        int teamId,
        int projectId,
        TaskCreateInputModel inputModel,
        CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        if (!await taskService.CanAccessProjectAsync(teamId, projectId, userId, cancellationToken))
        {
            return NotFound();
        }

        IReadOnlyCollection<TaskAssigneeViewModel> assignees = await taskService.GetAssignableMembersAsync(
            teamId, projectId, userId, cancellationToken);

        if (!ModelState.IsValid)
        {
            PopulateViewData(teamId, projectId, assignees, inputModel.AssigneeId);
            return View(inputModel);
        }

        if (inputModel.AssigneeId is not null && !assignees.Any(assignee => assignee.Id == inputModel.AssigneeId))
        {
            ModelState.AddModelError(nameof(inputModel.AssigneeId), "Choose a member of this team.");
            PopulateViewData(teamId, projectId, assignees, inputModel.AssigneeId);
            return View(inputModel);
        }

        int? taskId = await taskService.CreateTaskAsync(
            teamId, projectId, userId, inputModel, cancellationToken);

        if (taskId is null)
        {
            return NotFound();
        }

        return RedirectToAction(
            "Details",
            "Projects",
            new { teamId, projectId });
    }

    [HttpGet("{taskId:int}/edit")]
    public async Task<IActionResult> Edit(int teamId, int projectId, int taskId, CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        TaskCreateInputModel? model = await taskService.GetTaskForEditAsync(teamId, projectId, taskId, userId, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        await PopulateViewDataAsync(teamId, projectId, userId, model.AssigneeId, cancellationToken);
        ViewData["TaskId"] = taskId;
        return View(model);
    }

    [HttpPost("{taskId:int}/edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int teamId, int projectId, int taskId, TaskCreateInputModel inputModel, CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        if (!await taskService.CanAccessProjectAsync(teamId, projectId, userId, cancellationToken))
        {
            return NotFound();
        }

        IReadOnlyCollection<TaskAssigneeViewModel> assignees = await taskService.GetAssignableMembersAsync(
            teamId, projectId, userId, cancellationToken);

        if (!ModelState.IsValid)
        {
            PopulateViewData(teamId, projectId, assignees, inputModel.AssigneeId);
            ViewData["TaskId"] = taskId;
            return View(inputModel);
        }

        if (inputModel.AssigneeId is not null && !assignees.Any(assignee => assignee.Id == inputModel.AssigneeId))
        {
            ModelState.AddModelError(nameof(inputModel.AssigneeId), "Choose a member of this team.");
            PopulateViewData(teamId, projectId, assignees, inputModel.AssigneeId);
            ViewData["TaskId"] = taskId;
            return View(inputModel);
        }

        bool updated = await taskService.UpdateTaskAsync(teamId, projectId, taskId, userId, inputModel, cancellationToken);
        return updated ? RedirectToAction("Details", "Projects", new { teamId, projectId }) : NotFound();
    }

    [HttpPost("{taskId:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int teamId, int projectId, int taskId, CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        bool deleted = await taskService.DeleteTaskAsync(teamId, projectId, taskId, userId, cancellationToken);
        return deleted ? RedirectToAction("Details", "Projects", new { teamId, projectId }) : NotFound();
    }

    private async Task PopulateViewDataAsync(
        int teamId,
        int projectId,
        string userId,
        string? selectedAssigneeId,
        CancellationToken cancellationToken)
    {
        IReadOnlyCollection<TaskAssigneeViewModel> assignees = await taskService.GetAssignableMembersAsync(
            teamId, projectId, userId, cancellationToken);

        PopulateViewData(teamId, projectId, assignees, selectedAssigneeId);
    }

    private void PopulateViewData(
        int teamId,
        int projectId,
        IReadOnlyCollection<TaskAssigneeViewModel> assignees,
        string? selectedAssigneeId)
    {
        ViewData["TeamId"] = teamId;
        ViewData["ProjectId"] = projectId;
        ViewData["AssigneeOptions"] = new SelectList(
            assignees,
            nameof(TaskAssigneeViewModel.Id),
            nameof(TaskAssigneeViewModel.DisplayName),
            selectedAssigneeId);
    }
}
