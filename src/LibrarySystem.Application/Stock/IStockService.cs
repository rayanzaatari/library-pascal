namespace LibrarySystem.Application.Stock;

public interface IStockService
{
    Task AdjustStockAsync(
        int bookId,
        int quantity,
        string reason,
        string userId,
        CancellationToken ct = default);
}
