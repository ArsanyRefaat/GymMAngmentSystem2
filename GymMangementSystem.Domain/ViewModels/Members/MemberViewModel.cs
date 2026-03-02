using GymManagementSysytem.InfraStructure.Enums;

namespace GymMangementSystem.Domain.ViewModels.Members;

public class MemberViewModel
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string? photo { get; set; }

    public string Email { get; set; }

    public string Phone { get; set; }

    public string Gender { get; set; }

    public DateTime? DateOfBirth { get; set; } = null;

    public string? MemberShipSatrtDate { get; set; } = null;
    public string? MemberShipSatrtEndDate { get; set; } = null;

    public string? PlanName { get; set; } = null;

    public string Address { get; set; } 
}
