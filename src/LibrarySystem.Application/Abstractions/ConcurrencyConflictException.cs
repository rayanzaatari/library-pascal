namespace LibrarySystem.Application.Abstractions;

public class ConcurrencyConflictException : Exception
{
    public ConcurrencyConflictException()
        : base("The record was modified by another user.")
    {
    }
}
