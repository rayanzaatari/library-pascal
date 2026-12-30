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

    // Active loans pagination
    public async Task<IReadOnlyList<Loan>> GetActivePagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return await db.Loans
            .AsNoTracking()
            .Include(l => l.Book)
            .Where(l => l.ReturnedAtUtc == null)
            .OrderBy(l => l.DueAtUtc)
            .ThenBy(l => l.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public Task<int> CountAllActiveAsync(
        CancellationToken ct = default)
    {
        return db.Loans.CountAsync(
            l => l.ReturnedAtUtc == null, ct);
    }

    // Overdue loans pagination
    public async Task<IReadOnlyList<Loan>> GetOverduePagedAsync(
        DateTime nowUtc,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return await db.Loans
            .AsNoTracking()
            .Include(l => l.Book)
            .Where(l =>
                l.ReturnedAtUtc == null &&
                l.DueAtUtc < nowUtc)
            .OrderBy(l => l.DueAtUtc)
            .ThenBy(l => l.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public Task<int> CountOverdueAsync(
        DateTime nowUtc,
        CancellationToken ct = default)
    {
        return db.Loans.CountAsync(
            l => l.ReturnedAtUtc == null &&
                 l.DueAtUtc < nowUtc,
            ct);
    }

    // Borrower loan history pagination
    public async Task<IReadOnlyList<Loan>> GetByBorrowerPagedAsync(
        string borrowerId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return await db.Loans
            .AsNoTracking()
            .Include(l => l.Book)
            .Where(l => l.BorrowerId == borrowerId)
            .OrderByDescending(l => l.BorrowedAtUtc)
            .ThenByDescending(l => l.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public Task<int> CountByBorrowerAsync(
        string borrowerId,
        CancellationToken ct = default)
    {
        return db.Loans.CountAsync(
            l => l.BorrowerId == borrowerId, ct);
    }
    public void Add(Loan loan) =>
        db.Loans.Add(loan);
}