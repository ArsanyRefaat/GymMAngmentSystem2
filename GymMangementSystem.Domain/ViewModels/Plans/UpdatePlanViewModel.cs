using System.ComponentModel.DataAnnotations;

namespace GymMangementSystem.Domain.ViewModels.Plans;

public class UpdatePlanViewModel
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name must be less than 100 characters")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, ErrorMessage = "Description must be less than 500 characters")]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Duration is required")]
    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
    public int DurationInDays { get; set; }
}
