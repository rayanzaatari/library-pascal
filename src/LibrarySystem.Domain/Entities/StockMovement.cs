namespace LibrarySystem.Domain.Entities;

public class StockMovement
{
    private StockMovement() { }   

    public StockMovement(int bookId, int quantity, string reason, string createdByUserId, DateTime nowUtc)
    {
        ArgumentOutOfRangeException.ThrowIfZero(quantity);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ArgumentException.ThrowIfNullOrWhiteSpace(createdByUserId);
        BookId = bookId;
        Quantity = quantity;
        Reason = reason.Trim();
        CreatedByUserId = createdByUserId;
        CreatedAtUtc = nowUtc;
    }
    public StockMovement(Book book, int quantity, string reason, string createdByUserId, DateTime nowUtc)
    : this(0, quantity, reason, createdByUserId, nowUtc)
    {
        ArgumentNullException.ThrowIfNull(book);
        Book = book;
    }

    public int Id { get; private set; }
    public int BookId { get; private set; }
    public Book? Book { get; private set; }
    public int Quantity { get; private set; }   // positive adds copies, negative removes
    public string Reason { get; private set; } = string.Empty;
    public string CreatedByUserId { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
}