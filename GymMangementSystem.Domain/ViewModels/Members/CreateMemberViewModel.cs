using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Enums;
using GymMangementSystem.Domain.ViewModels.HealthRecords;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace GymMangementSystem.Domain.ViewModels.Members;

public class CreateMemberViewModel
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 2 and 50 Character")]
    public string Name { get; set; } = null!;
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [StringLength(100, ErrorMessage = "Email must be less than 100 Character")]
    public string Email { get; set; } = null!;
    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid Phone Number")]
    public string Phone { get; set; } = null!;

    public DateTime DateOfBirth { get; set; }


    [Required(ErrorMessage = "Profile photo is required")]
    public IFormFile PhotoFile { get; set; } = null!;
    public string? Photo { get; set; } = null!;
    public Gender Gender { get; set; } 
    [Required(ErrorMessage = "Building Number is required")]
    public int BuildingNumber { get; set; }
    [Required(ErrorMessage = "Street is required")]
    public string Street { get; set; } = null!;
    [Required(ErrorMessage = "City is required")]
    public string City { get; set; } = null!;

    [Required(ErrorMessage = "Health Record is required")]
    public HealthRecordViewModel CreateHealthRecord { get; set; } = null!;

}
