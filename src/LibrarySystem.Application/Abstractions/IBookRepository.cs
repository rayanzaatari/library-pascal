using LibrarySystem.Application.Books;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Abstractions;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(int id, CancellationToken ct);

    Task<BookDetails?> GetDetailsAsync(int id, CancellationToken ct);

    Task<IReadOnlyList<BookListItem>> SearchAsync(
        string? term,
        int? categoryId,
        CancellationToken ct);

    Task<IReadOnlyList<BookListItem>> SearchPagedAsync(
        string? term,
        int? categoryId,
        int pageNumber,
        int pageSize,
        CancellationToken ct);

    Task<int> CountAsync(
        string? term,
        int? categoryId,
        CancellationToken ct);


    Task<bool> IsbnExistsAsync(
        string isbn,
        int? exceptBookId,
        CancellationToken ct);

    void Add(Book book);
}