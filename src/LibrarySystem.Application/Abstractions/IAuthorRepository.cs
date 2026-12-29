using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Abstractions;

public interface IAuthorRepository
{
    Task<IReadOnlyList<Author>> ListAsync(CancellationToken ct);
    Task<Author?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> HasBooksAsync(int id, CancellationToken ct);
    void Add(Author author);
    void Remove(Author author);
}