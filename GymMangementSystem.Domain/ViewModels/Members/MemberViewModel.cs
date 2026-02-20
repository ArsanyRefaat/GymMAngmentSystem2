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

    public DateTime DateOfBirth { get; set; }

    public string MemberShipSatrtDate { get; set; }
    public string MemberShipSatrtEndDate { get; set; }

    public string PlanName { get; set; }

    public string Address { get; set; } 
}
