using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Books;

public interface IBookService
{
    Task<IReadOnlyList<BookListItem>> SearchAsync(
        string? term, int? categoryId, CancellationToken ct = default);

    Task<IReadOnlyList<BookListItem>> SearchPagedAsync(
    string? term,
    int? categoryId,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default);

    Task<int> CountAsync(
        string? term,
        int? categoryId,
        CancellationToken ct = default);

    Task<BookDetails?> GetDetailsAsync(
        int id, CancellationToken ct = default);

    Task<Result> CreateAsync(
        string isbn, string title, int authorId, int categoryId,
        int openingCopies, string userId, CancellationToken ct = default);

    Task<Result> UpdateAsync(
        int id, string isbn, string title, int authorId, int categoryId,
        CancellationToken ct = default);
}

public class BookService(
    IBookRepository books,
    IAuthorRepository authors,
    ICategoryRepository categories,
    IStockMovementRepository movements,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IBookService
{
    public Task<IReadOnlyList<BookListItem>> SearchAsync(
        string? term, int? categoryId, CancellationToken ct = default) =>
        books.SearchAsync(term, categoryId, ct);

    public Task<IReadOnlyList<BookListItem>> SearchPagedAsync(
    string? term,
    int? categoryId,
    int pageNumber,
    int pageSize,
    CancellationToken ct = default) =>
    books.SearchPagedAsync(
        term, categoryId, pageNumber, pageSize, ct);

    public Task<int> CountAsync(
        string? term,
        int? categoryId,
        CancellationToken ct = default) =>
        books.CountAsync(term, categoryId, ct);

    public Task<BookDetails?> GetDetailsAsync(
        int id, CancellationToken ct = default) =>
        books.GetDetailsAsync(id, ct);

    public async Task<Result> CreateAsync(
        string isbn, string title, int authorId, int categoryId,
        int openingCopies, string userId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return Result.Fail("Book_IsbnRequired");

        if (string.IsNullOrWhiteSpace(title))
            return Result.Fail("Book_TitleRequired");

        if (openingCopies < 0)
            return Result.Fail("Book_InvalidOpeningCopies");

        if (await authors.GetByIdAsync(authorId, ct) is null)
            return Result.Fail("Book_InvalidAuthor");

        if (await categories.GetByIdAsync(categoryId, ct) is null)
            return Result.Fail("Book_InvalidCategory");

        if (await books.IsbnExistsAsync(isbn.Trim(), null, ct))
            return Result.Fail("Book_DuplicateIsbn");

        var book = new Book(isbn, title, authorId, categoryId);

        books.Add(book);

        if (openingCopies > 0)
        {
            book.AddCopies(openingCopies);

            movements.Add(new StockMovement(
                book,
                openingCopies,
                "Stock_Opening",
                userId,
                clock.GetUtcNow().UtcDateTime));
        }

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            return Result.Fail("Book_ConcurrencyConflict");
        }

        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(
        int id, string isbn, string title, int authorId, int categoryId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return Result.Fail("Book_IsbnRequired");

        if (string.IsNullOrWhiteSpace(title))
            return Result.Fail("Book_TitleRequired");

        var book = await books.GetByIdAsync(id, ct);

        if (book is null)
            return Result.Fail("Book_NotFound");

        if (await authors.GetByIdAsync(authorId, ct) is null)
            return Result.Fail("Book_InvalidAuthor");

        if (await categories.GetByIdAsync(categoryId, ct) is null)
            return Result.Fail("Book_InvalidCategory");

        if (await books.IsbnExistsAsync(isbn.Trim(), id, ct))
            return Result.Fail("Book_DuplicateIsbn");

        book.UpdateDetails(isbn, title, authorId, categoryId);

        try
        {
            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            return Result.Fail("Book_ConcurrencyConflict");
        }

        return Result.Ok();
    }
}