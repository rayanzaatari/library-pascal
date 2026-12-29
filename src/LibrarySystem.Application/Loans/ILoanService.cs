using LibrarySystem.Application.Abstractions;

namespace LibrarySystem.Application.Loans;

public interface ILoanService
{
    Task<Result> IssueAsync(
        int bookId,
        string borrowerId,
        CancellationToken ct = default);
}