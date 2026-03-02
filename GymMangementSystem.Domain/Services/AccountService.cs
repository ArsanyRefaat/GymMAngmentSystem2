using GymManagementSystem.Domain.Interfaces;
using GymManagementSystem.Domain.ViewModels.Accounts;
using GymManagementSystem.Infrastructure.Entities;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.Domain.Services;

public class AccountService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : IAccountService
{

    #region User Management

    public async Task<Result> RegisterAsync(RegisterViewModel model)
    {
        if (await userManager.FindByNameAsync(model.UserName) != null)
        {
            return Result.Fail("Username already exists");
        }

        if (await userManager.FindByEmailAsync(model.Email) != null)
        {
            return Result.Fail("Email already exists");
        }

        var user = new ApplicationUser
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            UserName = model.UserName,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Fail($"User creation failed: {errors}");
        }

        return Result.Ok("User registered successfully");
    }

    public async Task<UserViewModel?> GetUserByIdAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
            return null;

        var roles = await userManager.GetRolesAsync(user);
        return MapToUserViewModel(user, roles);
    }

    public async Task<UserViewModel?> GetUserByEmailAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
            return null;

        var roles = await userManager.GetRolesAsync(user);
        return MapToUserViewModel(user, roles);
    }

    public async Task<UserViewModel?> GetUserByUserNameAsync(string userName)
    {
        var user = await userManager.FindByNameAsync(userName);
        if (user == null)
            return null;

        var roles = await userManager.GetRolesAsync(user);
        return MapToUserViewModel(user, roles);
    }

    public async Task<IEnumerable<UserViewModel>> GetAllUsersAsync()
    {
        var users = userManager.Users.ToList();
        var userViewModels = new List<UserViewModel>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            userViewModels.Add(MapToUserViewModel(user, roles));
        }

        return userViewModels;
    }

    public async Task<Result> UpdateUserAsync(string userId, UpdateUserViewModel model)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Fail("User not found");
        }

        // Check if email is already taken by another user
        var existingUser = await userManager.FindByEmailAsync(model.Email);
        if (existingUser != null && existingUser.Id != userId)
        {
            return Result.Fail("Email is already taken by another user");
        }

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.Email = model.Email;
        user.PhoneNumber = model.PhoneNumber;

        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Fail($"User update failed: {errors}");
        }

        return Result.Ok("User updated successfully");
    }

    public async Task<Result> DeleteUserAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Fail("User not found");
        }

        var result = await userManager.DeleteAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Fail($"User deletion failed: {errors}");
        }

        return Result.Ok("User deleted successfully");
    }

    public async Task<bool> UserExistsAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user != null;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        var user = await userManager.FindByEmailAsync(email);
        return user != null;
    }

    public async Task<bool> UserNameExistsAsync(string userName)
    {
        var user = await userManager.FindByNameAsync(userName);
        return user != null;
    }

    #endregion

    #region Password Management

    public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordViewModel model)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Fail("User not found");
        }

        var result = await userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Fail($"Password change failed: {errors}");
        }

        return Result.Ok("Password changed successfully");
    }

    public async Task<Result> ResetPasswordAsync(string userId, string newPassword)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Fail("User not found");
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, newPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Fail($"Password reset failed: {errors}");
        }

        return Result.Ok("Password reset successfully");
    }

    #endregion

    #region Role Management

    public async Task<IEnumerable<RoleViewModel>> GetAllRolesAsync()
    {
        var roles = roleManager.Roles.ToList();
        var roleViewModels = new List<RoleViewModel>();

        foreach (var role in roles)
        {
            var userCount = (await userManager.GetUsersInRoleAsync(role.Name!)).Count;
            roleViewModels.Add(new RoleViewModel
            {
                Id = role.Id,
                Name = role.Name!,
                UserCount = userCount
            });
        }

        return roleViewModels;
    }

    public async Task<RoleViewModel?> GetRoleByIdAsync(string roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role == null)
            return null;

        var userCount = (await userManager.GetUsersInRoleAsync(role.Name!)).Count;
        return new RoleViewModel
        {
            Id = role.Id,
            Name = role.Name!,
            UserCount = userCount
        };
    }

    public async Task<RoleViewModel?> GetRoleByNameAsync(string roleName)
    {
        var role = await roleManager.FindByNameAsync(roleName);
        if (role == null)
            return null;

        var userCount = (await userManager.GetUsersInRoleAsync(role.Name!)).Count;
        return new RoleViewModel
        {
            Id = role.Id,
            Name = role.Name!,
            UserCount = userCount
        };
    }

    public async Task<Result> CreateRoleAsync(CreateRoleViewModel model)
    {
        if (await roleManager.RoleExistsAsync(model.Name))
        {
            return Result.Fail("Role already exists");
        }

        var role = new IdentityRole { Name = model.Name };
        var result = await roleManager.CreateAsync(role);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Fail($"Role creation failed: {errors}");
        }

        return Result.Ok("Role created successfully");
    }

    public async Task<Result> DeleteRoleAsync(string roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role == null)
        {
            return Result.Fail("Role not found");
        }

        // Check if role has users
        var usersInRole = await userManager.GetUsersInRoleAsync(role.Name!);
        if (usersInRole.Any())
        {
            return Result.Fail($"Cannot delete role. {usersInRole.Count} user(s) are assigned to this role");
        }

        var result = await roleManager.DeleteAsync(role);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Fail($"Role deletion failed: {errors}");
        }

        return Result.Ok("Role deleted successfully");
    }

    public async Task<bool> RoleExistsAsync(string roleName)
    {
        return await roleManager.RoleExistsAsync(roleName);
    }

    #endregion

    #region User-Role Assignment

    public async Task<IEnumerable<string>> GetUserRolesAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
            return Enumerable.Empty<string>();

        return await userManager.GetRolesAsync(user);
    }

    public async Task<Result> AssignRoleToUserAsync(string userId, string roleName)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Fail("User not found");
        }

        if (!await roleManager.RoleExistsAsync(roleName))
        {
            return Result.Fail("Role not found");
        }

        if (await userManager.IsInRoleAsync(user, roleName))
        {
            return Result.Fail("User is already assigned to this role");
        }

        var result = await userManager.AddToRoleAsync(user, roleName);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Fail($"Role assignment failed: {errors}");
        }

        return Result.Ok("Role assigned successfully");
    }

    public async Task<Result> RemoveRoleFromUserAsync(string userId, string roleName)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Fail("User not found");
        }

        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            return Result.Fail("User is not assigned to this role");
        }

        var result = await userManager.RemoveFromRoleAsync(user, roleName);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Fail($"Role removal failed: {errors}");
        }

        return Result.Ok("Role removed successfully");
    }

    public async Task<Result> AssignRolesToUserAsync(string userId, IEnumerable<string> roleNames)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Fail("User not found");
        }

        // Validate all roles exist
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                return Result.Fail($"Role '{roleName}' not found");
            }
        }

        var result = await userManager.AddToRolesAsync(user, roleNames);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return Result.Fail($"Role assignment failed: {errors}");
        }

        return Result.Ok("Roles assigned successfully");
    }

    public async Task<bool> IsUserInRoleAsync(string userId, string roleName)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
            return false;

        return await userManager.IsInRoleAsync(user, roleName);
    }

    #endregion

    #region Private Helper Methods

    private static UserViewModel MapToUserViewModel(ApplicationUser user, IEnumerable<string> roles)
    {
        return new UserViewModel
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserName = user.UserName!,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,
            EmailConfirmed = user.EmailConfirmed,
            Roles = roles
        };
    }

    #endregion
}


