using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Authors;

public interface IAuthorService
{
    Task<IReadOnlyList<Author>> ListAsync(CancellationToken ct = default);
    Task<Author?> GetAsync(int id, CancellationToken ct = default);
    Task<Result> CreateAsync(string fullName, CancellationToken ct = default);
    Task<Result> UpdateAsync(int id, string fullName, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

public class AuthorService(IAuthorRepository authors, IUnitOfWork unitOfWork) : IAuthorService
{
    public Task<IReadOnlyList<Author>> ListAsync(CancellationToken ct = default) =>
        authors.ListAsync(ct);

    public Task<Author?> GetAsync(int id, CancellationToken ct = default) =>
        authors.GetByIdAsync(id, ct);

    public async Task<Result> CreateAsync(string fullName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return Result.Fail("Author_NameRequired");
        authors.Add(new Author(fullName));
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(int id, string fullName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return Result.Fail("Author_NameRequired");
        var author = await authors.GetByIdAsync(id, ct);
        if (author is null) return Result.Fail("Author_NotFound");
        author.Rename(fullName);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var author = await authors.GetByIdAsync(id, ct);
        if (author is null) return Result.Fail("Author_NotFound");
        if (await authors.HasBooksAsync(id, ct)) return Result.Fail("Author_HasBooks");
        authors.Remove(author);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Ok();
    }
}