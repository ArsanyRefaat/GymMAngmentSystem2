using GymManagementSystem.Infrastructure.enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Domain.ViewModels.Trainers;

public class TrainerUpdateViewModel
{
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    [StringLength(100, ErrorMessage = "Email must not exceed 100 characters")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Phone number is required")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid phone number")]
    public string Phone { get; set; } = null!;

    [Required(ErrorMessage = "Building number is required")]
    [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "Street is required")]
    public string Street { get; set; } = null!;

    [Required(ErrorMessage = "City is required")]
    [RegularExpression(@"^[a-zA-Z\\s]+$", ErrorMessage = "City can only contain letters and spaces")]
    public string City { get; set; } = null!;

    [Required(ErrorMessage = "Specialist is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Specialist is required")]
    public Specialities Specialist { get; set; }
}

