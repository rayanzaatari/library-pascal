using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class LoanRepository(LibraryDbContext db) : ILoanRepository
{
    public async Task<IReadOnlyList<Loan>> GetByBorrowerAsync(
    string borrowerId,
    CancellationToken ct = default)
    {
        return await db.Loans
            .AsNoTracking()
            .Include(l => l.Book)
            .Where(l => l.BorrowerId == borrowerId)
            .OrderByDescending(l => l.BorrowedAtUtc)
            .ToListAsync(ct);
    }
    public async Task<IReadOnlyList<Loan>> GetActiveAsync(
    CancellationToken ct = default)
    {
        return await db.Loans
            .Include(l => l.Book)
            .Where(l => l.ReturnedAtUtc == null)
            .OrderBy(l => l.DueAtUtc)
            .ToListAsync(ct);
    }
    public Task<int> CountActiveAsync(
        string borrowerId,
        CancellationToken ct = default) =>
        db.Loans.CountAsync(
            l => l.BorrowerId == borrowerId &&
                 l.ReturnedAtUtc == null,
            ct);

    public Task<bool> HasActiveLoanAsync(
        string borrowerId,
        int bookId,
        CancellationToken ct = default) =>
        db.Loans.AnyAsync(
            l => l.BorrowerId == borrowerId &&
                 l.BookId == bookId &&
                 l.ReturnedAtUtc == null,
            ct);

    public Task<Loan?> GetByIdAsync(
        int id,
        CancellationToken ct = default) =>
        db.Loans
            .Include(l => l.Book)
            .FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<IReadOnlyList<Loan>> GetOverdueAsync(
        DateTime nowUtc,
        CancellationToken ct = default)
    {
        return await db.Loans
            .AsNoTracking()
            .Include(l => l.Book)
            .Where(l =>
                l.ReturnedAtUtc == null &&
                l.DueAtUtc < nowUtc)
            .OrderBy(l => l.DueAtUtc)
            .ToListAsync(ct);
    }

    public void Add(Loan loan) =>
        db.Loans.Add(loan);
}