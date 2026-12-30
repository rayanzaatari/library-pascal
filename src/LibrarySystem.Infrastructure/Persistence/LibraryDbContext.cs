using Microsoft.Extensions.Logging;
using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence;

public class LibraryDbContext(
    DbContextOptions<LibraryDbContext> options,
    ILogger<LibraryDbContext> logger)
    : IdentityDbContext<ApplicationUser>(options), IUnitOfWork
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    async Task<int> IUnitOfWork.SaveChangesAsync(
        CancellationToken ct)
    {
        try
        {
            return await SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogWarning(
                ex,
                "Concurrency conflict occurred while saving database changes.");

            throw new ConcurrencyConflictException();
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(LibraryDbContext).Assembly);
    }
}