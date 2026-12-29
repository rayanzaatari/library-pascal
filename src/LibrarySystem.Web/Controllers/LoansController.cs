using LibrarySystem.Application.Books;
using LibrarySystem.Application.Loans;
using LibrarySystem.Application.Users;
using LibrarySystem.Domain.Constants;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Librarian}")]
public class LoansController(
    ILoanService loanService,
    IUserService userService,
    IBookService bookService,
    IStringLocalizer<SharedResource> L) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Issue(CancellationToken ct)
    {
        await LoadDropdowns(ct);

        return View(new IssueLoanViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Issue(
        IssueLoanViewModel model,
        CancellationToken ct)
    {
        var users = await userService.GetAllAsync(ct);

        var validBorrower = users.Any(u =>
            u.Id == model.BorrowerId &&
            u.Role == AppRoles.Borrower &&
            u.IsActive);

        if (!validBorrower)
        {
            ModelState.AddModelError(
                nameof(model.BorrowerId),
                L["Loan_InvalidBorrower"]);
        }

        if (!ModelState.IsValid)
        {
            await LoadDropdowns(ct);
            return View(model);
        }

        var result = await loanService.IssueAsync(
            model.BookId,
            model.BorrowerId,
            ct);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(
                string.Empty,
                L[result.ErrorCode!]);

            await LoadDropdowns(ct);
            return View(model);
        }

        TempData["Success"] = L["Loan_IssuedSuccessfully"].Value;

        return RedirectToAction(nameof(Issue));
    }
    [HttpGet]
    public async Task<IActionResult> Active(CancellationToken ct)
    {
        var loans = await loanService.GetActiveAsync(ct);

        return View(loans);
    }
    [HttpGet]
    public async Task<IActionResult> Overdue(CancellationToken ct)
    {
        var loans = await loanService.GetOverdueAsync(ct);

        return View(loans);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(
     int loanId,
     CancellationToken ct)
    {
        var result = await loanService.ReturnAsync(loanId, ct);

        if (!result.Succeeded)
        {
            TempData["Error"] = L[result.ErrorCode!].Value;
        }
        else
        {
            TempData["Success"] = L["Loan_ReturnedSuccessfully"].Value;
        }

        return RedirectToAction(nameof(Active));
    }
    private async Task LoadDropdowns(CancellationToken ct)
    {
        var users = await userService.GetAllAsync(ct);

        ViewBag.Borrowers = users
            .Where(u => u.Role == AppRoles.Borrower && u.IsActive)
            .Select(u => new SelectListItem
            {
                Value = u.Id,
                Text = $"{u.FullName} ({u.Email})"
            })
            .ToList();

        var books = await bookService.SearchAsync(
            null, null, ct);

        ViewBag.Books = books
    .Where(b => b.AvailableCopies > 0)
    .Select(b => new SelectListItem
    {
        Value = b.Id.ToString(),
        Text = $"{b.Title} ({L["AvailableCopiesCount", b.AvailableCopies]})"
    })
    .ToList();
    }
}