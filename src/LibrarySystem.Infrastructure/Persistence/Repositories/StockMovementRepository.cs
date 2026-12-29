using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class StockMovementRepository(LibraryDbContext db)
    : IStockMovementRepository
{
    public void Add(StockMovement movement)
    {
        db.StockMovements.Add(movement);
    }
}