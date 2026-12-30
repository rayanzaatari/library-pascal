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

    // Active loans pagination
    Task<IReadOnlyList<LoanListItem>> GetActivePagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<int> CountAllActiveAsync(
        CancellationToken ct = default);

    // Overdue loans pagination
    Task<IReadOnlyList<LoanListItem>> GetOverduePagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<int> CountOverdueAsync(
        CancellationToken ct = default);

    // Borrower history pagination
    Task<IReadOnlyList<LoanListItem>> GetByBorrowerPagedAsync(
        string borrowerId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<int> CountByBorrowerAsync(
        string borrowerId,
        CancellationToken ct = default);
}