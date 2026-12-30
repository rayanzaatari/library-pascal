using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Abstractions;

public interface ILoanRepository
{
    Task<int> CountActiveAsync(
        string borrowerId,
        CancellationToken ct = default);

    Task<bool> HasActiveLoanAsync(
        string borrowerId,
        int bookId,
        CancellationToken ct = default);

    Task<Loan?> GetByIdAsync(
        int id,
        CancellationToken ct = default);

    Task<IReadOnlyList<Loan>> GetOverdueAsync(
        DateTime nowUtc,
        CancellationToken ct = default);

    Task<IReadOnlyList<Loan>> GetActiveAsync(
        CancellationToken ct = default);

    Task<IReadOnlyList<Loan>> GetByBorrowerAsync(
        string borrowerId,
        CancellationToken ct = default);

    // Active loans pagination
    Task<IReadOnlyList<Loan>> GetActivePagedAsync(
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<int> CountAllActiveAsync(
        CancellationToken ct = default);

    // Overdue loans pagination
    Task<IReadOnlyList<Loan>> GetOverduePagedAsync(
        DateTime nowUtc,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<int> CountOverdueAsync(
        DateTime nowUtc,
        CancellationToken ct = default);

    // Borrower loan history pagination
    Task<IReadOnlyList<Loan>> GetByBorrowerPagedAsync(
        string borrowerId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    Task<int> CountByBorrowerAsync(
        string borrowerId,
        CancellationToken ct = default);

    void Add(Loan loan);
}