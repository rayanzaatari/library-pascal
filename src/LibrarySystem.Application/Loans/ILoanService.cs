using LibrarySystem.Application.Abstractions;

namespace LibrarySystem.Application.Loans;

public interface ILoanService
{
    Task<Result> IssueAsync(
        int bookId,
        string borrowerId,
        CancellationToken ct = default);

    Task<Result> ReturnAsync(
        int loanId,
        CancellationToken ct = default);

    Task<IReadOnlyList<LoanListItem>> GetOverdueAsync(
    CancellationToken ct = default);

    Task<IReadOnlyList<LoanListItem>> GetActiveAsync(
    CancellationToken ct = default);

    Task<IReadOnlyList<LoanListItem>> GetByBorrowerAsync(
    string borrowerId,
    CancellationToken ct = default);
}