using GymManagementSystem.Domain.ViewModels.Accounts;

namespace GymManagementSystem.Domain.Interfaces;

public interface IAccountService
{
    // User Management
    Task<Result> RegisterAsync(RegisterViewModel model);
    Task<UserViewModel?> GetUserByIdAsync(string userId);
    Task<UserViewModel?> GetUserByEmailAsync(string email);
    Task<UserViewModel?> GetUserByUserNameAsync(string userName);
    Task<IEnumerable<UserViewModel>> GetAllUsersAsync();
    Task<Result> UpdateUserAsync(string userId, UpdateUserViewModel model);
    Task<Result> DeleteUserAsync(string userId);
    Task<bool> UserExistsAsync(string userId);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> UserNameExistsAsync(string userName);

    // Password Management
    Task<Result> ChangePasswordAsync(string userId, ChangePasswordViewModel model);
    Task<Result> ResetPasswordAsync(string userId, string newPassword);

    // Role Management
    Task<IEnumerable<RoleViewModel>> GetAllRolesAsync();
    Task<RoleViewModel?> GetRoleByIdAsync(string roleId);
    Task<RoleViewModel?> GetRoleByNameAsync(string roleName);
    Task<Result> CreateRoleAsync(CreateRoleViewModel model);
    Task<Result> DeleteRoleAsync(string roleId);
    Task<bool> RoleExistsAsync(string roleName);

    // User-Role Assignment
    Task<IEnumerable<string>> GetUserRolesAsync(string userId);
    Task<Result> AssignRoleToUserAsync(string userId, string roleName);
    Task<Result> RemoveRoleFromUserAsync(string userId, string roleName);
    Task<Result> AssignRolesToUserAsync(string userId, IEnumerable<string> roleNames);
    Task<bool> IsUserInRoleAsync(string userId, string roleName);
}

