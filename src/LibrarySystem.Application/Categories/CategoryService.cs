using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Categories;

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct = default);
    Task<Category?> GetAsync(int id, CancellationToken ct = default);
    Task<Result> CreateAsync(string name, CancellationToken ct = default);
    Task<Result> UpdateAsync(int id, string name, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}

public class CategoryService(ICategoryRepository categories, IUnitOfWork unitOfWork) : ICategoryService
{
    public Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct = default) =>
        categories.ListAsync(ct);

    public Task<Category?> GetAsync(int id, CancellationToken ct = default) =>
        categories.GetByIdAsync(id, ct);

    public async Task<Result> CreateAsync(string name, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name)) return Result.Fail("Category_NameRequired");
        categories.Add(new Category(name));
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(int id, string name, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name)) return Result.Fail("Category_NameRequired");
        var category = await categories.GetByIdAsync(id, ct);
        if (category is null) return Result.Fail("Category_NotFound");
        category.Rename(name);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var category = await categories.GetByIdAsync(id, ct);
        if (category is null) return Result.Fail("Category_NotFound");
        if (await categories.HasBooksAsync(id, ct)) return Result.Fail("Category_HasBooks");
        categories.Remove(category);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Ok();
    }
}