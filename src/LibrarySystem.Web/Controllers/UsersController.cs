using System.Security.Claims;
using LibrarySystem.Application.Users;
using LibrarySystem.Domain.Constants;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class UsersController(
    IUserService userService,
    IStringLocalizer<SharedResource> L) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var users = await userService.GetAllAsync(ct);
        return View(users);
    }

    [HttpGet]
    public IActionResult CreateLibrarian()
    {
        return View(new CreateLibrarianViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateLibrarian(
        CreateLibrarianViewModel model,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await userService.CreateLibrarianAsync(
            model.FullName,
            model.Email,
            model.Password,
            ct);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(
                string.Empty,
                LocalizeError(result.ErrorCode));

            return View(model);
        }

        TempData["Success"] = L["Users_LibrarianCreated"].Value;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(
        string userId,
        string newRole,
        CancellationToken ct)
    {
        var currentAdminId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(currentAdminId))
            return Challenge();

        var result = await userService.ChangeRoleAsync(
            userId,
            newRole,
            currentAdminId,
            ct);

        if (!result.Succeeded)
        {
            TempData["Error"] = LocalizeError(result.ErrorCode);
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = L["Users_RoleUpdated"].Value;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(
        string userId,
        CancellationToken ct)
    {
        var currentAdminId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(currentAdminId))
            return Challenge();

        var result = await userService.DeactivateAsync(
            userId,
            currentAdminId,
            ct);

        if (!result.Succeeded)
        {
            TempData["Error"] = LocalizeError(result.ErrorCode);
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = L["Users_Deactivated"].Value;

        return RedirectToAction(nameof(Index));
    }

    private string LocalizeError(string? errorCode)
    {
        if (string.IsNullOrWhiteSpace(errorCode))
            return L["Users_OperationFailed"].Value;

        var localized = L[errorCode];

        return localized.ResourceNotFound
            ? L["Users_OperationFailed"].Value
            : localized.Value;
    }
}
