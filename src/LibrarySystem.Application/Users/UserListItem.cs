namespace LibrarySystem.Application.Users;

public record UserListItem(
    string Id,
    string FullName,
    string Email,
    string Role,
    bool IsActive
);