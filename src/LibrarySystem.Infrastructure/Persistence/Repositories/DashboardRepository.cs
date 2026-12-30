using LibrarySystem.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class DashboardRepository(LibraryDbContext db)
    : IDashboardRepository
{
    public Task<int> CountBooksAsync(
        CancellationToken ct = default) =>
        db.Books.CountAsync(ct);

    public async Task<int> CountAvailableCopiesAsync(
        CancellationToken ct = default)
    {
        return await db.Books
            .SumAsync(b => (int?)b.AvailableCopies, ct) ?? 0;
    }

    public Task<int> CountActiveLoansAsync(
        CancellationToken ct = default) =>
        db.Loans.CountAsync(
            l => l.ReturnedAtUtc == null,
            ct);

    public Task<int> CountOverdueLoansAsync(
        DateTime nowUtc,
        CancellationToken ct = default) =>
        db.Loans.CountAsync(
            l => l.ReturnedAtUtc == null &&
                 l.DueAtUtc < nowUtc,
            ct);
}