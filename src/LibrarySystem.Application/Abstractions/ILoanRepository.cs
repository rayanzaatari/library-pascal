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

    void Add(Loan loan);
}