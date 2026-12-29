using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Loans;

public class LoanService(
    ILoanRepository loans,
    IBookRepository books,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ILoanService
{
    public async Task<Result> IssueAsync(
        int bookId,
        string borrowerId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(borrowerId))
            return Result.Fail("Loan_InvalidBorrower");

        var book = await books.GetByIdAsync(bookId, ct);

        if (book is null)
            return Result.Fail("Book_NotFound");

        if (book.AvailableCopies <= 0)
            return Result.Fail("Loan_NoCopies");

        var activeCount =
            await loans.CountActiveAsync(borrowerId, ct);

        if (activeCount >= 3)
            return Result.Fail("Loan_MaxActiveReached");

        var alreadyBorrowed =
            await loans.HasActiveLoanAsync(
                borrowerId, bookId, ct);

        if (alreadyBorrowed)
            return Result.Fail("Loan_AlreadyBorrowed");

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        var loan = new Loan(
            bookId,
            borrowerId,
            nowUtc,
            14);

        book.CheckOut();

        loans.Add(loan);

        await unitOfWork.SaveChangesAsync(ct);

        return Result.Ok();
    }
}