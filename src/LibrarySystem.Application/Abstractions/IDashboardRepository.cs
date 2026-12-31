namespace LibrarySystem.Application.Abstractions;

public interface IDashboardRepository
{
    Task<int> CountBooksAsync(
        CancellationToken ct = default);

    Task<int> CountAvailableCopiesAsync(
        CancellationToken ct = default);

    Task<int> CountActiveLoansAsync(
        CancellationToken ct = default);

    Task<int> CountOverdueLoansAsync(
        DateTime nowUtc,
        CancellationToken ct = default);
}
