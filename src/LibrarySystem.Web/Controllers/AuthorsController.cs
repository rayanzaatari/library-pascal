using LibrarySystem.Application.Authors;
using LibrarySystem.Domain.Constants;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Librarian}")]
public class AuthorsController(
    IAuthorService authors, IStringLocalizer<SharedResource> localizer) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var list = await authors.ListAsync(ct);
        return View(list.Select(a => new AuthorViewModel { Id = a.Id, FullName = a.FullName }).ToList());
    }

    [HttpGet]
    public IActionResult Create() => View(new AuthorViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AuthorViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await authors.CreateAsync(model.FullName, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, localizer[result.ErrorCode!]);
            return View(model);
        }
        TempData["Success"] = localizer["Common_Saved"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var author = await authors.GetAsync(id, ct);
        if (author is null) return NotFound();
        return View(new AuthorViewModel { Id = author.Id, FullName = author.FullName });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AuthorViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await authors.UpdateAsync(model.Id, model.FullName, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, localizer[result.ErrorCode!]);
            return View(model);
        }
        TempData["Success"] = localizer["Common_Saved"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await authors.DeleteAsync(id, ct);
        if (result.Succeeded) TempData["Success"] = localizer["Common_Deleted"].Value;
        else TempData["Error"] = localizer[result.ErrorCode!].Value;
        return RedirectToAction(nameof(Index));
    }
}