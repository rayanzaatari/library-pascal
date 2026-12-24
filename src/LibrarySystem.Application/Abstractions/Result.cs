namespace LibrarySystem.Application.Abstractions;

public record Result(bool Succeeded, string? ErrorCode)
{
    public static Result Ok() => new(true, null);
    public static Result Fail(string errorCode) => new(false, errorCode);
}