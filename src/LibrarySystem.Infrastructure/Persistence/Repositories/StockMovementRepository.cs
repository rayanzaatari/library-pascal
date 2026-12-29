using LibrarySystem.Application.Abstractions;
using LibrarySystem.Application.Books;
using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class StockMovementRepository(LibraryDbContext db)
    : IStockMovementRepository
{
    public void Add(StockMovement movement) =>
        db.StockMovements.Add(movement);

    public async Task<IReadOnlyList<StockMovementListItem>> GetByBookIdAsync(
        int bookId,
        CancellationToken ct = default)
    {
        return await db.StockMovements
            .AsNoTracking()
            .Where(m => m.BookId == bookId)
            .OrderByDescending(m => m.CreatedAtUtc)
            .Select(m => new StockMovementListItem(
                m.Id,
                m.BookId,
                m.Quantity,
                m.Reason,
                m.CreatedByUserId,
                m.CreatedAtUtc
            ))
            .ToListAsync(ct);
    }
}
