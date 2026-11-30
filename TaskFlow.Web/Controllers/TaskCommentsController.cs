using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web.ViewModels.Tasks;

namespace TaskFlow.Web.Controllers;

[Authorize]
[Route("teams/{teamId:int}/projects/{projectId:int}/tasks/{taskId:int}")]
public class TaskCommentsController(ITaskCommentService commentService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Details(int teamId, int projectId, int taskId, CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        TaskDetailsViewModel? model = await commentService.GetTaskDetailsAsync(teamId, projectId, taskId, userId, cancellationToken);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost("comments")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int teamId, int projectId, int taskId, [Bind(Prefix = "NewComment")] CommentCreateInputModel inputModel, CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        if (!ModelState.IsValid)
        {
            TaskDetailsViewModel? page = await commentService.GetTaskDetailsAsync(teamId, projectId, taskId, userId, cancellationToken);
            if (page is null) return NotFound();
            page.NewComment = inputModel;
            return View("Details", page);
        }

        bool added = await commentService.AddCommentAsync(teamId, projectId, taskId, userId, inputModel, cancellationToken);
        if (!added) return NotFound();
        return RedirectToAction(nameof(Details), new { teamId, projectId, taskId });
    }
}
