using System.ComponentModel.DataAnnotations;

namespace GymMangementSystem.Domain.ViewModels.Members;

public class MemberToUpdateViewModel
{
    public string Name { get; set; }=null!;

    public string? photo { get; set; }
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid Email Address")]
    [StringLength(100, ErrorMessage = "Email must be less than 100 Character")]
    public string Email { get; set; }=null!;
    [Required(ErrorMessage = "Phone is required")]
    [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid Phone Number")]
    public string Phone { get; set; }=null!;
    [Required(ErrorMessage = "Building Number is required")]

    public int BuildingNumber { get; set; }

    [Required(ErrorMessage = "City is required")]
    public string City { get; set; }=null!;

    public string Street { get; set; }=null!;

}
