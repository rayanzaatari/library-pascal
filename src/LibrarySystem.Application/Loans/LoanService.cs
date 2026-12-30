using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Loans;

public class LoanService(
    ILoanRepository loans,
    IBookRepository books,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ILoanService
{
    private const int MaxActiveLoans = 3;
    private const int LoanDurationDays = 14;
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

        if (activeCount >= MaxActiveLoans)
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
                    LoanDurationDays);

        book.CheckOut();

        loans.Add(loan);

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            return Result.Fail("Loan_ConcurrencyConflict");
        }

        return Result.Ok();
    }

    public async Task<Result> ReturnAsync(
        int loanId,
        CancellationToken ct = default)
    {
        var loan = await loans.GetByIdAsync(loanId, ct);

        if (loan is null)
            return Result.Fail("Loan_NotFound");

        if (loan.ReturnedAtUtc is not null)
            return Result.Fail("Loan_AlreadyReturned");

        var book = await books.GetByIdAsync(loan.BookId, ct);

        if (book is null)
            return Result.Fail("Book_NotFound");

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        loan.Return(nowUtc);

        book.CheckIn();

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            return Result.Fail("Loan_ConcurrencyConflict");
        }

        return Result.Ok();
    }

    public async Task<IReadOnlyList<LoanListItem>> GetOverdueAsync(
        CancellationToken ct = default)
    {
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        var overdueLoans = await loans.GetOverdueAsync(nowUtc, ct);

        return overdueLoans.Select(loan => new LoanListItem(
            loan.Id,
            loan.BookId,
            loan.Book.Title,
            loan.BorrowerId,
            loan.BorrowedAtUtc,
            loan.DueAtUtc
        )).ToList();
    }

    public async Task<IReadOnlyList<LoanListItem>> GetActiveAsync(
        CancellationToken ct = default)
    {
        var activeLoans = await loans.GetActiveAsync(ct);

        return activeLoans.Select(loan => new LoanListItem(
            loan.Id,
            loan.BookId,
            loan.Book.Title,
            loan.BorrowerId,
            loan.BorrowedAtUtc,
            loan.DueAtUtc
        )).ToList();
    }

    public async Task<IReadOnlyList<LoanListItem>> GetByBorrowerAsync(
        string borrowerId,
        CancellationToken ct = default)
    {
        var borrowerLoans = await loans.GetByBorrowerAsync(
            borrowerId, ct);

        return borrowerLoans.Select(loan => new LoanListItem(
            loan.Id,
            loan.BookId,
            loan.Book.Title,
            loan.BorrowerId,
            loan.BorrowedAtUtc,
            loan.DueAtUtc,
            loan.ReturnedAtUtc
        )).ToList();
    }

    // Active loans pagination
    public async Task<IReadOnlyList<LoanListItem>> GetActivePagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var activeLoans = await loans.GetActivePagedAsync(
            pageNumber, pageSize, ct);

        return activeLoans.Select(loan => new LoanListItem(
            loan.Id,
            loan.BookId,
            loan.Book.Title,
            loan.BorrowerId,
            loan.BorrowedAtUtc,
            loan.DueAtUtc
        )).ToList();
    }

    public Task<int> CountAllActiveAsync(
        CancellationToken ct = default) =>
        loans.CountAllActiveAsync(ct);

    // Overdue loans pagination
    public async Task<IReadOnlyList<LoanListItem>> GetOverduePagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        var overdueLoans = await loans.GetOverduePagedAsync(
            nowUtc, pageNumber, pageSize, ct);

        return overdueLoans.Select(loan => new LoanListItem(
            loan.Id,
            loan.BookId,
            loan.Book.Title,
            loan.BorrowerId,
            loan.BorrowedAtUtc,
            loan.DueAtUtc
        )).ToList();
    }

    public Task<int> CountOverdueAsync(
        CancellationToken ct = default)
    {
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;

        return loans.CountOverdueAsync(nowUtc, ct);
    }

    // Borrower history pagination
    public async Task<IReadOnlyList<LoanListItem>> GetByBorrowerPagedAsync(
        string borrowerId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var borrowerLoans = await loans.GetByBorrowerPagedAsync(
            borrowerId, pageNumber, pageSize, ct);

        return borrowerLoans.Select(loan => new LoanListItem(
            loan.Id,
            loan.BookId,
            loan.Book.Title,
            loan.BorrowerId,
            loan.BorrowedAtUtc,
            loan.DueAtUtc,
            loan.ReturnedAtUtc
        )).ToList();
    }

    public Task<int> CountByBorrowerAsync(
        string borrowerId,
        CancellationToken ct = default) =>
        loans.CountByBorrowerAsync(borrowerId, ct);
}