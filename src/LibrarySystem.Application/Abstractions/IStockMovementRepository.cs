using LibrarySystem.Application.Books;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Abstractions;

public interface IStockMovementRepository
{
    void Add(StockMovement movement);

    Task<IReadOnlyList<StockMovementListItem>> GetByBookIdAsync(
        int bookId,
        CancellationToken ct = default);
}
