using LibrarySystem.Application.Categories;
using LibrarySystem.Domain.Constants;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Librarian}")]
public class CategoriesController(
    ICategoryService categories, IStringLocalizer<SharedResource> localizer) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var list = await categories.ListAsync(ct);
        return View(list.Select(c => new CategoryViewModel { Id = c.Id, Name = c.Name }).ToList());
    }

    [HttpGet]
    public IActionResult Create() => View(new CategoryViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await categories.CreateAsync(model.Name, ct);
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
        var category = await categories.GetAsync(id, ct);
        if (category is null) return NotFound();
        return View(new CategoryViewModel { Id = category.Id, Name = category.Name });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await categories.UpdateAsync(model.Id, model.Name, ct);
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
        var result = await categories.DeleteAsync(id, ct);
        if (result.Succeeded) TempData["Success"] = localizer["Common_Deleted"].Value;
        else TempData["Error"] = localizer[result.ErrorCode!].Value;
        return RedirectToAction(nameof(Index));
    }
}