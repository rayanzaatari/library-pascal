using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class AuthorRepository(LibraryDbContext db) : IAuthorRepository
{
    public async Task<IReadOnlyList<Author>> ListAsync(CancellationToken ct) =>
        await db.Authors.AsNoTracking().OrderBy(a => a.FullName).ToListAsync(ct);

    public Task<Author?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Authors.FirstOrDefaultAsync(a => a.Id == id, ct);

    public Task<bool> HasBooksAsync(int id, CancellationToken ct) =>
        db.Books.AnyAsync(b => b.AuthorId == id, ct);

    public void Add(Author author) => db.Authors.Add(author);

    public void Remove(Author author) => db.Authors.Remove(author);
}