namespace LibrarySystem.Application.Books;

public record BookListItem(
    int Id,
    string Isbn,
    string Title,
    string AuthorName,
    string CategoryName,
    int TotalCopies,
    int AvailableCopies);

public record BookDetails(
    int Id,
    string Isbn,
    string Title,
    int AuthorId,
    string AuthorName,
    int CategoryId,
    string CategoryName,
    int TotalCopies,
    int AvailableCopies);

public record StockMovementListItem(
    int Id,
    int BookId,
    int Quantity,
    string Reason,
    string CreatedByUserId,
    DateTime CreatedAtUtc);