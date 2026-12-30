using LibrarySystem.Application.Abstractions;
using LibrarySystem.Application.Books;
using LibrarySystem.Application.Loans;
using LibrarySystem.Domain.Entities;
using Xunit;

namespace LibrarySystem.Tests;

public class LoanServiceTests
{
    [Fact]
    public async Task IssueAsync_BorrowsAvailableBook()
    {
        var book = CreateBook(2);
        var books = new FakeBookRepository { Book = book };
        var loans = new FakeLoanRepository();
        var unitOfWork = new FakeUnitOfWork();

        var service = new LoanService(
            loans, books, unitOfWork, TimeProvider.System);

        var result = await service.IssueAsync(1, "borrower1");

        Assert.True(result.Succeeded);


        Assert.Equal(1, book.AvailableCopies);
        Assert.Single(loans.AddedLoans);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task IssueAsync_DoesNotBorrowWhenNoCopies()
    {
        var book = CreateBook(0);
        var books = new FakeBookRepository { Book = book };
        var loans = new FakeLoanRepository();
        var unitOfWork = new FakeUnitOfWork();

        var service = new LoanService(
            loans, books, unitOfWork, TimeProvider.System);

        var result = await service.IssueAsync(1, "borrower1");

        Assert.False(result.Succeeded);
        Assert.Equal("Loan_NoCopies", result.ErrorCode);
        Assert.Empty(loans.AddedLoans);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task IssueAsync_PreventsMoreThanThreeLoans()
    {
        var book = CreateBook(5);
        var books = new FakeBookRepository { Book = book };
        var loans = new FakeLoanRepository
        {
            ActiveCount = 3
        };
        var unitOfWork = new FakeUnitOfWork();

        var service = new LoanService(
            loans, books, unitOfWork, TimeProvider.System);

        var result = await service.IssueAsync(1, "borrower1");

        Assert.False(result.Succeeded);
        Assert.Equal("Loan_MaxActiveReached", result.ErrorCode);

        Assert.Empty(loans.AddedLoans);
        Assert.Equal(5, book.AvailableCopies);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task IssueAsync_PreventsBorrowingSameBookTwice()
    {
        var book = CreateBook(3);
        var books = new FakeBookRepository { Book = book };
        var loans = new FakeLoanRepository
        {
            AlreadyBorrowed = true
        };
        var unitOfWork = new FakeUnitOfWork();

        var service = new LoanService(
            loans, books, unitOfWork, TimeProvider.System);

        await service.IssueAsync(1, "borrower1");

        Assert.Empty(loans.AddedLoans);
        Assert.Equal(3, book.AvailableCopies);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task ReturnAsync_RestoresAvailableCopy()
    {
        var book = CreateBook(2);
        book.CheckOut();

        var loan = new Loan(
            1, "borrower1", DateTime.UtcNow, 14);

        var books = new FakeBookRepository { Book = book };
        var loans = new FakeLoanRepository
        {
            ExistingLoan = loan
        };
        var unitOfWork = new FakeUnitOfWork();

        var service = new LoanService(
            loans, books, unitOfWork, TimeProvider.System);

        await service.ReturnAsync(1);

        Assert.Equal(2, book.AvailableCopies);
        Assert.NotNull(loan.ReturnedAtUtc);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task GetOverdueAsync_UsesFakeTimeProvider()
    {
        var fakeDate = new DateTimeOffset(
            2026, 12, 29, 0, 0, 0, TimeSpan.Zero);

        var timeProvider = new FakeTimeProvider(fakeDate);

        var loans = new FakeLoanRepository();
        var books = new FakeBookRepository();
        var unitOfWork = new FakeUnitOfWork();

        var service = new LoanService(
            loans, books, unitOfWork, timeProvider);

        var result = await service.GetOverdueAsync();

        Assert.Equal(
            fakeDate.UtcDateTime,
            loans.LastOverdueCheckUtc);

        Assert.Empty(result);
    }
    [Fact]
    public async Task IssueAsync_HandlesConcurrencyConflict()
    {
        var book = CreateBook(2);
        var books = new FakeBookRepository { Book = book };
        var loans = new FakeLoanRepository();

        var unitOfWork = new FakeUnitOfWork
        {
            SimulateConcurrencyConflict = true
        };

        var service = new LoanService(
            loans, books, unitOfWork, TimeProvider.System);

        var result = await service.IssueAsync(1, "borrower1");

        Assert.False(result.Succeeded);
        Assert.Equal("Loan_ConcurrencyConflict", result.ErrorCode);
        Assert.Equal(1, unitOfWork.SaveCount);
    }
    [Fact]
    public async Task ReturnAsync_HandlesConcurrencyConflict()
    {
        var book = CreateBook(2);
        book.CheckOut();

        var loan = new Loan(
            1, "borrower1", DateTime.UtcNow, 14);

        var books = new FakeBookRepository { Book = book };

        var loans = new FakeLoanRepository
        {
            ExistingLoan = loan
        };

        var unitOfWork = new FakeUnitOfWork
        {
            SimulateConcurrencyConflict = true
        };

        var service = new LoanService(
            loans, books, unitOfWork, TimeProvider.System);

        var result = await service.ReturnAsync(1);

        Assert.False(result.Succeeded);
        Assert.Equal("Loan_ConcurrencyConflict", result.ErrorCode);
        Assert.Equal(1, unitOfWork.SaveCount);
    }
    private static Book CreateBook(int copies)
    {
        var book = new Book(
            "123456", "Test Book", 1, 1);

        if (copies > 0)
            book.AddCopies(copies);

        return book;
    }

    // Fake Loan Repository
    private class FakeLoanRepository : ILoanRepository
    {
        public DateTime? LastOverdueCheckUtc { get; private set; }
        public int ActiveCount { get; set; }
        public bool AlreadyBorrowed { get; set; }
        public Loan? ExistingLoan { get; set; }

        public List<Loan> AddedLoans { get; } = new();

        public Task<int> CountActiveAsync(
            string borrowerId,
            CancellationToken ct = default)
        {
            return Task.FromResult(ActiveCount);
        }

        public Task<bool> HasActiveLoanAsync(
            string borrowerId,
            int bookId,
            CancellationToken ct = default)
        {
            return Task.FromResult(AlreadyBorrowed);
        }

        public Task<Loan?> GetByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            return Task.FromResult(ExistingLoan);
        }

        public Task<IReadOnlyList<Loan>> GetOverdueAsync(
     DateTime nowUtc,
     CancellationToken ct = default)
        {
            LastOverdueCheckUtc = nowUtc;

            return Task.FromResult<IReadOnlyList<Loan>>(
                new List<Loan>());
        }

        public Task<IReadOnlyList<Loan>> GetActiveAsync(
            CancellationToken ct = default)
        {
            return Task.FromResult<IReadOnlyList<Loan>>(
                new List<Loan>());
        }

        public Task<IReadOnlyList<Loan>> GetByBorrowerAsync(
            string borrowerId,
            CancellationToken ct = default)
        {
            return Task.FromResult<IReadOnlyList<Loan>>(
                new List<Loan>());
        }

        public Task<IReadOnlyList<Loan>> GetActivePagedAsync(
    int pageNumber,
    int pageSize,
    CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> CountAllActiveAsync(
            CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Loan>> GetOverduePagedAsync(
            DateTime nowUtc,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> CountOverdueAsync(
            DateTime nowUtc,
            CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Loan>> GetByBorrowerPagedAsync(
            string borrowerId,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<int> CountByBorrowerAsync(
            string borrowerId,
            CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
        public void Add(Loan loan)
        {
            AddedLoans.Add(loan);
        }
    }

    
    // Fake Book Repository
    private class FakeBookRepository : IBookRepository
    {
        public Book? Book { get; set; }

        public Task<Book?> GetByIdAsync(
            int id,
            CancellationToken ct)
        {
            return Task.FromResult(Book);
        }

        public Task<BookDetails?> GetDetailsAsync(
            int id,
            CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<BookListItem>> SearchAsync(
            string? term,
            int? categoryId,
            CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<BookListItem>> SearchPagedAsync(
            string? term,
            int? categoryId,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<int> CountAsync(
            string? term,
            int? categoryId,
            CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsbnExistsAsync(
            string isbn,
            int? exceptBookId,
            CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public void Add(Book book)
        {
            Book = book;
        }
    }
    // Fake Unit of Work
    private class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveCount { get; private set; }

        public bool SimulateConcurrencyConflict { get; set; }

        public Task<int> SaveChangesAsync(
            CancellationToken ct = default)
        {
            SaveCount++;

            if (SimulateConcurrencyConflict)
                throw new ConcurrencyConflictException();

            return Task.FromResult(1);
        }
    }
    private class FakeTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FakeTimeProvider(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        public override DateTimeOffset GetUtcNow()
        {
            return _utcNow;
        }
    }
}