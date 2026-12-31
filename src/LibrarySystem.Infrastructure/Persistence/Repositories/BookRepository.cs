using LibrarySystem.Application.Abstractions;
using LibrarySystem.Application.Books;
using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class BookRepository(LibraryDbContext db) : IBookRepository
{
    public Task<Book?> GetByIdAsync(
        int id,
        CancellationToken ct) =>
        db.Books.FirstOrDefaultAsync(b => b.Id == id, ct);

    public Task<BookDetails?> GetDetailsAsync(
        int id,
        CancellationToken ct) =>
        db.Books
            .AsNoTracking()
            .Where(b => b.Id == id)
            .Select(b => new BookDetails(
                b.Id,
                b.Isbn,
                b.Title,
                b.AuthorId,
                b.Author!.FullName,
                b.CategoryId,
                b.Category!.Name,
                b.TotalCopies,
                b.AvailableCopies
            ))
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<BookListItem>> SearchAsync(
        string? term,
        int? categoryId,
        CancellationToken ct)
    {
        var query = db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(term))
        {
            term = term.Trim();

            query = query.Where(b =>
                b.Title.Contains(term) ||
                b.Isbn.Contains(term) ||
                b.Author!.FullName.Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(b =>
                b.CategoryId == categoryId.Value);
        }

        return await query
            .OrderBy(b => b.Title)
            .Select(b => new BookListItem(
                b.Id,
                b.Isbn,
                b.Title,
                b.Author!.FullName,
                b.Category!.Name,
                b.TotalCopies,
                b.AvailableCopies
            ))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<BookListItem>> SearchPagedAsync(
    string? term,
    int? categoryId,
    int pageNumber,
    int pageSize,
    CancellationToken ct)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(term))
        {
            term = term.Trim();

            query = query.Where(b =>
                b.Title.Contains(term) ||
                b.Isbn.Contains(term) ||
                b.Author!.FullName.Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(b =>
                b.CategoryId == categoryId.Value);
        }

        return await query
            .OrderBy(b => b.Title)
            .ThenBy(b => b.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookListItem(
                b.Id,
                b.Isbn,
                b.Title,
                b.Author!.FullName,
                b.Category!.Name,
                b.TotalCopies,
                b.AvailableCopies
            ))
            .ToListAsync(ct);
    }

    public async Task<int> CountAsync(
        string? term,
        int? categoryId,
        CancellationToken ct)
    {
        var query = db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(term))
        {
            term = term.Trim();

            query = query.Where(b =>
                b.Title.Contains(term) ||
                b.Isbn.Contains(term) ||
                b.Author!.FullName.Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(b =>
                b.CategoryId == categoryId.Value);
        }

        return await query.CountAsync(ct);
    }
    public Task<bool> IsbnExistsAsync(
        string isbn,
        int? exceptBookId,
        CancellationToken ct) =>
        db.Books.AnyAsync(
            b => b.Isbn == isbn &&
                 (!exceptBookId.HasValue ||
                  b.Id != exceptBookId.Value),
            ct);

    public void Add(Book book) =>
        db.Books.Add(book);
}
