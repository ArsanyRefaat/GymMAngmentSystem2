using GymManagementSystem.Infrastructure.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymMangementSystem.Domain.ViewModels.HealthRecords;

public class HealthRecordViewModel
{
    [Required(ErrorMessage = "Blood type is required")]
    [Range(1, 8, ErrorMessage = "Please select a valid blood type")]
    public Blood BloodType { get; set; }
    [Required(ErrorMessage = "Weight is required")]
    [Range(1, 300, ErrorMessage = "Weight must be between 1 and 300 kg")]
    public decimal Weight { get; set; }
    [Required(ErrorMessage = "Height is required")]
    [Range(100, 300, ErrorMessage = "Height must be between 100 and 300 meters")]
    public decimal Height { get; set; }
    public string? Notes { get; set; }

}
