using LibrarySystem.Application.Abstractions;

namespace LibrarySystem.Application.Users;

public interface IUserService
{
    Task<IReadOnlyList<UserListItem>> GetAllAsync(
        CancellationToken ct = default);

    Task<Result> CreateLibrarianAsync(
        string fullName,
        string email,
        string password,
        CancellationToken ct = default);

    Task<Result> ChangeRoleAsync(
    string userId,
    string newRole,
    string currentAdminId,
    CancellationToken ct = default);

    Task<Result> DeactivateAsync(
    string userId,
    string currentAdminId,
    CancellationToken ct = default);
}
