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

    void Add(Loan loan);
}