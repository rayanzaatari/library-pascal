namespace LibrarySystem.Application.Loans;

public record LoanListItem(
    int Id,
    int BookId,
    string BookTitle,
    string BorrowerId,
    DateTime BorrowedAtUtc,
    DateTime DueAtUtc,
    DateTime? ReturnedAtUtc = null)
{
    public string BorrowerDisplayName { get; init; } = string.Empty;
}
