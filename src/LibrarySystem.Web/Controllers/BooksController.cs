using LibrarySystem.Application.Abstractions;
using LibrarySystem.Application.Authors;
using LibrarySystem.Application.Books;
using LibrarySystem.Application.Categories;
using LibrarySystem.Domain.Constants;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using LibrarySystem.Infrastructure.Identity;

namespace LibrarySystem.Web.Controllers;

[Authorize]
public class BooksController(
    IBookService books,
    IAuthorService authors,
    ICategoryService categories,
    IStockMovementRepository stockMovements,
    UserManager<ApplicationUser> users,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    // Everyone who is logged in can browse books.
    public async Task<IActionResult> Index(
      string? term,
      int? categoryId,
      int page = 1,
      CancellationToken ct = default)
    {
        const int pageSize = 10;

        page = Math.Clamp(page, 1, 100000);

        var totalBooks = await books.CountAsync(term, categoryId, ct);

        var totalPages = Math.Max(
            1,
            (int)Math.Ceiling(totalBooks / (double)pageSize));

        page = Math.Min(page, totalPages);

        var results = await books.SearchPagedAsync(
            term,
            categoryId,
            page,
            pageSize,
            ct);

        ViewBag.Term = term;
        ViewBag.CategoryId = categoryId;
        ViewBag.Categories = await categories.ListAsync(ct);

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.TotalBooks = totalBooks;

        return View(results);
    }

    // Everyone who is logged in can view book details.
    public async Task<IActionResult> Details(
    int id,
    CancellationToken ct)
    {
        var book = await books.GetDetailsAsync(id, ct);

        if (book is null)
            return NotFound();

        if (User.IsInRole(AppRoles.Admin) ||
            User.IsInRole(AppRoles.Librarian))
        {
            ViewBag.StockMovements =
                await stockMovements.GetByBookIdAsync(id, ct);
        }

        return View(book);
    }

    // Only Admin and Librarian can create books.
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Librarian}")]
    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        await LoadDropdowns(ct);

        return View(new BookViewModel());
    }

    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Librarian}")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        BookViewModel model,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdowns(ct);
            return View(model);
        }

        var userId = users.GetUserId(User);

        if (userId is null)
            return Challenge();

        var result = await books.CreateAsync(
            model.Isbn,
            model.Title,
            model.AuthorId,
            model.CategoryId,
            model.OpeningCopies,
            userId,
            ct);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(
                string.Empty,
                localizer[result.ErrorCode!]);

            await LoadDropdowns(ct);
            return View(model);
        }

        TempData["Success"] = localizer["Common_Saved"].Value;

        return RedirectToAction(nameof(Index));
    }

    // Only Admin and Librarian can edit books.
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Librarian}")]
    [HttpGet]
    public async Task<IActionResult> Edit(
        int id,
        CancellationToken ct)
    {
        var book = await books.GetDetailsAsync(id, ct);

        if (book is null)
            return NotFound();

        var model = new BookViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            AuthorId = book.AuthorId,
            CategoryId = book.CategoryId
        };

        await LoadDropdowns(ct);

        return View(model);
    }

    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Librarian}")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        BookViewModel model,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdowns(ct);
            return View(model);
        }

        var result = await books.UpdateAsync(
            model.Id,
            model.Isbn,
            model.Title,
            model.AuthorId,
            model.CategoryId,
            ct);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(
                string.Empty,
                localizer[result.ErrorCode!]);

            await LoadDropdowns(ct);
            return View(model);
        }

        TempData["Success"] = localizer["Common_Saved"].Value;

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdowns(CancellationToken ct)
    {
        ViewBag.Authors = await authors.ListAsync(ct);
        ViewBag.Categories = await categories.ListAsync(ct);
    }
}
