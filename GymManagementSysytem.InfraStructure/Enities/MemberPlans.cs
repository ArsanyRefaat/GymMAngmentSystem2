namespace GymManagementSysytem.InfraStructure.Enities;

public class MemberPlans: BaseEntity
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public int PlanId { get; set; }
    public PlanMember Plan { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }



}
