using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Stock;

public class StockService(
    IBookRepository books,
    IStockMovementRepository movements,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IStockService
{
    public async Task AdjustStockAsync(
        int bookId,
        int quantity,
        string reason,
        string userId,
        CancellationToken ct = default)
    {
        if (quantity == 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var book = await books.GetByIdAsync(bookId, ct)
            ?? throw new KeyNotFoundException("Book not found.");

        if (quantity > 0)
            book.AddCopies(quantity);
        else
            book.RemoveCopies(checked(-quantity));

        var movement = new StockMovement(
            bookId,
            quantity,
            reason,
            userId,
            timeProvider.GetUtcNow().UtcDateTime);

        movements.Add(movement);

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            throw new DomainException("Stock_ConcurrencyConflict");
        }
    }
}