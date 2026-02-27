using GymManagementSysytem.InfraStructure.Services.Plan;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSysytem.InfraStructure.Enities;

public class PlanMember:BaseEntity
{
    public IEnumerable<PlanViewModel> Select;

    [Required]
    public string Name { get; set; }=null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int DurationInDays { get; set; }
    [Required]
    public bool IsActive { get; set; } = true;

    public ICollection<MemberPlans> MemberPlans { get; set; } = [];


}
