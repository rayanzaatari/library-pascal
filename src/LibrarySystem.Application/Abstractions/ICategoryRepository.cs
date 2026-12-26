using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Abstractions;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct);
    Task<Category?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> HasBooksAsync(int id, CancellationToken ct);
    void Add(Category category);
    void Remove(Category category);
}