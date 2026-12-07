using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web.ViewModels.Tasks;

namespace TaskFlow.Web.Controllers;

[Authorize]
[Route("teams/{teamId:int}/projects/{projectId:int}/tasks/{taskId:int}/subtasks")]
public class SubtasksController(ISubtaskService subtaskService, ITaskCommentService taskCommentService) : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int teamId, int projectId, int taskId, [Bind(Prefix = "NewSubtask")] SubtaskCreateInputModel inputModel, CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        if (!ModelState.IsValid)
        {
            TaskDetailsViewModel? page = await taskCommentService.GetTaskDetailsAsync(teamId, projectId, taskId, userId, cancellationToken);
            if (page is null) return NotFound();
            page.NewSubtask = inputModel;
            return View("~/Views/TaskComments/Details.cshtml", page);
        }

        bool created = await subtaskService.AddAsync(teamId, projectId, taskId, userId, inputModel, cancellationToken);
        if (!created) return NotFound();
        return RedirectToAction("Details", "TaskComments", new { teamId, projectId, taskId });
    }

    [HttpPost("{subtaskId:int}/completion", Name = "SetSubtaskCompletion")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetCompletion(int teamId, int projectId, int taskId, int subtaskId, bool isCompleted, CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        bool updated = await subtaskService.SetCompletionAsync(teamId, projectId, taskId, subtaskId, userId, isCompleted, cancellationToken);
        return updated ? RedirectToAction("Details", "TaskComments", new { teamId, projectId, taskId }) : NotFound();
    }

    [HttpPost("{subtaskId:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int teamId, int projectId, int taskId, int subtaskId, CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        bool deleted = await subtaskService.DeleteAsync(teamId, projectId, taskId, subtaskId, userId, cancellationToken);
        return deleted ? RedirectToAction("Details", "TaskComments", new { teamId, projectId, taskId }) : NotFound();
    }
}
