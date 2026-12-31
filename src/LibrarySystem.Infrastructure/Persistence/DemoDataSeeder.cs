using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibrarySystem.Infrastructure.Persistence;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<LibraryDbContext>();

        // Do not seed before the database schema exists.
        if (!await db.Database.CanConnectAsync())
            return;

        // Preserve existing library data.
        if (await db.Books.AnyAsync())
            return;

        var author = await db.Authors
            .FirstOrDefaultAsync(a => a.FullName == "George Orwell");

        if (author is null)
        {
            author = new Author("George Orwell");
            db.Authors.Add(author);
        }

        var category = await db.Categories
            .FirstOrDefaultAsync(c => c.Name == "Fiction");

        if (category is null)
        {
            category = new Category("Fiction");
            db.Categories.Add(category);
        }

        await db.SaveChangesAsync();

        var book = new Book(
            "9780451524935",
            "1984",
            author.Id,
            category.Id);

        book.AddCopies(5);

        db.Books.Add(book);

        await db.SaveChangesAsync();
    }
}