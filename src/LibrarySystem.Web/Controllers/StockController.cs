using LibrarySystem.Domain.Common;
using Microsoft.Extensions.Localization;
using LibrarySystem.Application.Stock;
using LibrarySystem.Application.Books;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = "Admin,Librarian")]
public class StockController(
    IStockService stockService,
    IBookService bookService,
    IStringLocalizer<SharedResource> L) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Adjust(
        int id,
        CancellationToken ct)
    {
        var book = await bookService.GetDetailsAsync(id, ct);

        if (book == null)
            return NotFound();

        var model = new AdjustStockViewModel
        {
            BookId = book.Id,
            BookTitle = book.Title
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Adjust(
        AdjustStockViewModel model,
        CancellationToken ct)
    {
        if (model.Quantity == 0)
            ModelState.AddModelError(
                nameof(model.Quantity),
                L["QuantityCannotBeZero"]);

        if (!ModelState.IsValid)
            return View(model);

        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Challenge();

        try
        {
            await stockService.AdjustStockAsync(
                model.BookId,
                model.Quantity,
                model.Reason,
                userId,
                ct);

            TempData["Success"] =
                L["StockUpdatedSuccessfully"].Value;

            return RedirectToAction(
                "Details",
                "Books",
                new { id = model.BookId });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(
                string.Empty,
                L[ex.Code]);

            return View(model);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ArgumentException)
        {
            ModelState.AddModelError(
                string.Empty,
                L["Stock_InvalidAdjustment"]);

            return View(model);
        }
    }
}