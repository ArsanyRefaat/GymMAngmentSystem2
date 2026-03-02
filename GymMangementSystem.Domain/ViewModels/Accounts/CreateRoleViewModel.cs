using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Domain.ViewModels.Accounts;

public class CreateRoleViewModel
{
    [Required(ErrorMessage = "Role name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Role name must be between 2 and 50 characters")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Role name can only contain letters, numbers, and underscores")]
    public string Name { get; set; } = null!;
}

