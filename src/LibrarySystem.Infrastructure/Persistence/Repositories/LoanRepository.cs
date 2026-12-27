using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class LoanRepository(LibraryDbContext db) : ILoanRepository
{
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

    public void Add(Loan loan) =>
        db.Loans.Add(loan);
}