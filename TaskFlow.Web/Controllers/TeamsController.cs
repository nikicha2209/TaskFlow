using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Services.Interfaces;
using TaskFlow.Web.ViewModels.Teams;

namespace TaskFlow.Web.Controllers;

[Authorize]
public class TeamsController(ITeamService teamService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Members(int teamId, CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();

        TeamMembersViewModel? model = await teamService.GetMembersAsync(teamId, userId, cancellationToken);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMember(int teamId, TeamMembersViewModel model, CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();

        if (!ModelState.IsValid)
        {
            TeamMembersViewModel? current = await teamService.GetMembersAsync(teamId, userId, cancellationToken);
            if (current is null) return NotFound();
            current.AddMember = model.AddMember;
            return View("Members", current);
        }

        AddTeamMemberResult result = await teamService.AddMemberAsync(teamId, userId, model.AddMember, cancellationToken);
        if (result == AddTeamMemberResult.TeamNotFoundOrForbidden) return NotFound();
        if (result == AddTeamMemberResult.Added) return RedirectToAction(nameof(Members), new { teamId });

        TeamMembersViewModel? page = await teamService.GetMembersAsync(teamId, userId, cancellationToken);
        if (page is null) return NotFound();
        page.AddMember = model.AddMember;
        ModelState.AddModelError("AddMember.Email", result == AddTeamMemberResult.UserNotFound
            ? "No account was found with this email address."
            : "This user is already a member of the team.");
        return View("Members", page);
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        TeamIndexViewModel viewModel = await teamService
            .GetMyTeamsAsync(userId, cancellationToken);

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new TeamCreateInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        TeamCreateInputModel inputModel,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(inputModel);
        }

        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        await teamService.CreateTeamAsync(inputModel, userId, cancellationToken);

        return RedirectToAction(nameof(Index));
    }
}
