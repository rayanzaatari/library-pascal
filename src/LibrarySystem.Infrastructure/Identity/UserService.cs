using LibrarySystem.Application.Abstractions;
using LibrarySystem.Domain.Constants;
using LibrarySystem.Application.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Identity;

public class UserService(
    UserManager<ApplicationUser> users) : IUserService
{
    public async Task<Result> ChangeRoleAsync(
    string userId,
    string newRole,
    string currentAdminId,
    CancellationToken ct = default)
    {
        // Validate the requested role.
        if (newRole != AppRoles.Admin &&
            newRole != AppRoles.Librarian &&
            newRole != AppRoles.Borrower)
        {
            return Result.Fail("User_InvalidRole");
        }

        var user = await users.FindByIdAsync(userId);

        if (user == null)
            return Result.Fail("User_NotFound");

        var currentRoles = await users.GetRolesAsync(user);

        // An Admin cannot demote their own account.
        if (userId == currentAdminId &&
            currentRoles.Contains(AppRoles.Admin) &&
            newRole != AppRoles.Admin)
        {
            return Result.Fail("User_CannotDemoteSelf");
        }

        // No change needed.
        if (currentRoles.Count == 1 &&
            currentRoles.Contains(newRole))
        {
            return Result.Ok();
        }

        // Remove existing roles.
        if (currentRoles.Count > 0)
        {
            var removeResult = await users.RemoveFromRolesAsync(
                user, currentRoles);

            if (!removeResult.Succeeded)
                return Result.Fail("User_RoleChangeFailed");
        }

        // Assign the new role.
        var addResult = await users.AddToRoleAsync(user, newRole);

        if (!addResult.Succeeded)
        {
            // Attempt to restore the original roles.
            if (currentRoles.Count > 0)
                await users.AddToRolesAsync(user, currentRoles);

            return Result.Fail("User_RoleChangeFailed");
        }

        // Invalidate existing authentication sessions.
        await users.UpdateSecurityStampAsync(user);

        return Result.Ok();
    }
    public async Task<Result> DeactivateAsync(
    string userId,
    string currentAdminId,
    CancellationToken ct = default)
    {
        // Prevent Admin from deactivating their own account.
        if (userId == currentAdminId)
            return Result.Fail("User_CannotDeactivateSelf");

        // Find the user.
        var user = await users.FindByIdAsync(userId);

        if (user == null)
            return Result.Fail("User_NotFound");

        // Check whether the user is already inactive.
        if (!user.IsActive)
            return Result.Fail("User_AlreadyInactive");

        // Deactivate the account.
        user.IsActive = false;

        var result = await users.UpdateAsync(user);

        if (!result.Succeeded)
            return Result.Fail("User_DeactivationFailed");

        // Invalidate existing authentication sessions.
        var stampResult = await users.UpdateSecurityStampAsync(user);

        if (!stampResult.Succeeded)
            return Result.Fail("User_SecurityStampUpdateFailed");

        return Result.Ok();
    }
    public async Task<Result> CreateLibrarianAsync(
    string fullName,
    string email,
    string password,
    CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return Result.Fail("User_FullNameRequired");

        if (string.IsNullOrWhiteSpace(email))
            return Result.Fail("User_EmailRequired");

        if (string.IsNullOrWhiteSpace(password))
            return Result.Fail("User_PasswordRequired");

        email = email.Trim();

        if (await users.FindByEmailAsync(email) != null)
            return Result.Fail("User_DuplicateEmail");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName.Trim(),
            IsActive = true
        };

        var result = await users.CreateAsync(user, password);

        if (!result.Succeeded)
            return Result.Fail(
                string.Join("; ", result.Errors.Select(e => e.Description)));

        var roleResult = await users.AddToRoleAsync(user, AppRoles.Librarian);

        if (!roleResult.Succeeded)
        {
            await users.DeleteAsync(user);

            return Result.Fail("User_RoleAssignmentFailed");
        }

        return Result.Ok();
    }
    public async Task<IReadOnlyList<UserListItem>> GetAllAsync(
        CancellationToken ct = default)
    {
        var allUsers = await users.Users
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .ToListAsync(ct);

        var result = new List<UserListItem>();

        foreach (var user in allUsers)
        {
            var roles = await users.GetRolesAsync(user);

            result.Add(new UserListItem(
                user.Id,
                user.FullName,
                user.Email ?? string.Empty,
                string.Join(", ", roles),
                user.IsActive
            ));
        }

        return result;
    }
}