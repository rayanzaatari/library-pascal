using LibrarySystem.Domain.Entities;
using LibrarySystem.Domain.Common;
using Xunit;

namespace LibrarySystem.Tests;

public class LoanTests
{
    [Fact]
    public void Return_SetsReturnedDate()
    {
        var now = new DateTime(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc);

        var loan = new Loan(1, "borrower1", now, 14);

        loan.Return(now.AddDays(5));

        Assert.Equal(now.AddDays(5), loan.ReturnedAtUtc);
    }

    [Fact]
    public void Return_ThrowsWhenAlreadyReturned()
    {
        var now = new DateTime(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc);

        var loan = new Loan(1, "borrower1", now, 14);

        loan.Return(now.AddDays(5));

        Assert.Throws<DomainException>(() => loan.Return(now.AddDays(6)));
    }

    [Fact]
    public void Return_MakesLoanNotOverdue()
    {
        var now = new DateTime(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc);

        var loan = new Loan(1, "borrower1", now, 14);

        loan.Return(now.AddDays(5));

        Assert.False(loan.IsOverdue(now.AddDays(20)));
    }
}