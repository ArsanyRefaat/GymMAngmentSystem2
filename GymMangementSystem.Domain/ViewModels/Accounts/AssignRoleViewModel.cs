using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Domain.ViewModels.Accounts;

public class AssignRoleViewModel
{
    [Required(ErrorMessage = "User ID is required")]
    public string UserId { get; set; } = null!;

    [Required(ErrorMessage = "Role name is required")]
    public string RoleName { get; set; } = null!;
}

