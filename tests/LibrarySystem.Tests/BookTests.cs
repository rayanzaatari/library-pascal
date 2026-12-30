using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Common;
using Xunit;

namespace LibrarySystem.Tests;

public class BookTests
{
    [Fact]
    public void AddCopies_IncreasesTotalAndAvailable()
    {
        var book = new Book("123", "Test Book", 1, 1);

        book.AddCopies(5);

        Assert.Equal(5, book.TotalCopies);
        Assert.Equal(5, book.AvailableCopies);
    }

    [Fact]
    public void RemoveCopies_DecreasesTotalAndAvailable()
    {
        var book = new Book("123", "Test Book", 1, 1);
        book.AddCopies(5);

        book.RemoveCopies(2);

        Assert.Equal(3, book.TotalCopies);
        Assert.Equal(3, book.AvailableCopies);
    }

    [Fact]
    public void RemoveCopies_ThrowsWhenNotEnoughAvailable()
    {
        var book = new Book("123", "Test Book", 1, 1);
        book.AddCopies(2);

        Assert.Throws<DomainException>(() => book.RemoveCopies(3));
    }

    [Fact]
    public void CheckOut_DecreasesAvailableCopies()
    {
        var book = new Book("123", "Test Book", 1, 1);
        book.AddCopies(2);

        book.CheckOut();

        Assert.Equal(1, book.AvailableCopies);
        Assert.Equal(2, book.TotalCopies);
    }

    [Fact]
    public void CheckOut_ThrowsWhenNoCopiesAvailable()
    {
        var book = new Book("123", "Test Book", 1, 1);

        Assert.Throws<DomainException>(() => book.CheckOut());
    }

    [Fact]
    public void CheckIn_IncreasesAvailableCopies()
    {
        var book = new Book("123", "Test Book", 1, 1);
        book.AddCopies(2);
        book.CheckOut();

        book.CheckIn();

        Assert.Equal(2, book.AvailableCopies);
    }
}