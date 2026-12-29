using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Books;

public interface IBookService
{
    Task<IReadOnlyList<BookListItem>> SearchAsync(
        string? term, int? categoryId, CancellationToken ct = default);
    Task<BookDetails?> GetDetailsAsync(int id, CancellationToken ct = default);
    Task<Result> CreateAsync(
        string isbn, string title, int authorId, int categoryId,
        int openingCopies, string userId, CancellationToken ct = default);
    Task<Result> UpdateAsync(
        int id, string isbn, string title, int authorId, int categoryId,
        CancellationToken ct = default);
}

public class BookService(
    IBookRepository books, IStockMovementRepository movements,
    IUnitOfWork unitOfWork, TimeProvider clock) : IBookService
{
    public Task<IReadOnlyList<BookListItem>> SearchAsync(
        string? term, int? categoryId, CancellationToken ct = default) =>
        books.SearchAsync(term, categoryId, ct);

    public Task<BookDetails?> GetDetailsAsync(int id, CancellationToken ct = default) =>
        books.GetDetailsAsync(id, ct);

    public async Task<Result> CreateAsync(
        string isbn, string title, int authorId, int categoryId,
        int openingCopies, string userId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(isbn)) return Result.Fail("Book_IsbnRequired");
        if (string.IsNullOrWhiteSpace(title)) return Result.Fail("Book_TitleRequired");
        if (openingCopies < 0) return Result.Fail("Book_InvalidOpeningCopies");
        if (await books.IsbnExistsAsync(isbn.Trim(), null, ct)) return Result.Fail("Book_DuplicateIsbn");

        var book = new Book(isbn, title, authorId, categoryId);
        books.Add(book);
        if (openingCopies > 0)
        {
            book.AddCopies(openingCopies);
            movements.Add(new StockMovement(
                book, openingCopies, "Stock_Opening", userId, clock.GetUtcNow().UtcDateTime));
        }
        await unitOfWork.SaveChangesAsync(ct);   // book, copies and movement in one transaction
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(
        int id, string isbn, string title, int authorId, int categoryId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(isbn)) return Result.Fail("Book_IsbnRequired");
        if (string.IsNullOrWhiteSpace(title)) return Result.Fail("Book_TitleRequired");
        var book = await books.GetByIdAsync(id, ct);
        if (book is null) return Result.Fail("Book_NotFound");
        if (await books.IsbnExistsAsync(isbn.Trim(), id, ct)) return Result.Fail("Book_DuplicateIsbn");

        book.UpdateDetails(isbn, title, authorId, categoryId);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Ok();
    }
}