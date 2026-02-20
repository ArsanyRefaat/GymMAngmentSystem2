namespace GymManagementSysytem.InfraStructure.Enities;

public class Member : GymUser
{
    public DateTime JoinDate { get; set; }
    public string? photo { get; set; }
    public HealthRecord HealthRecord { get; set; } = null!;
    public ICollection<MemberPlans> MemberPlans { get; set; } = [];
    public ICollection<MemberSessions> MemberSessions { get; set; } = [];

}
