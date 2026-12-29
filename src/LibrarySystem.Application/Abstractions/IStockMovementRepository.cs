using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Abstractions;

public interface IStockMovementRepository
{
    void Add(StockMovement movement);
}