using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LibrarySystem.Web.Models;
using LibrarySystem.Application.Abstractions;

namespace LibrarySystem.Web.Controllers;

public class HomeController(
    IDashboardRepository dashboard,
    TimeProvider timeProvider) : Controller
{
    public async Task<IActionResult> Index(
        CancellationToken ct)
    {
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        ViewBag.TotalBooks =
            await dashboard.CountBooksAsync(ct);

        ViewBag.AvailableCopies =
            await dashboard.CountAvailableCopiesAsync(ct);

        ViewBag.ActiveLoans =
            await dashboard.CountActiveLoansAsync(ct);

        ViewBag.OverdueLoans =
            await dashboard.CountOverdueLoansAsync(nowUtc, ct);

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }

    [HttpGet]
    public IActionResult NotFoundPage()
    {
        Response.StatusCode = 404;

        return View();
    }
}