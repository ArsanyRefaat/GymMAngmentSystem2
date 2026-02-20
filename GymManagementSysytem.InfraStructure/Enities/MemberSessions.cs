namespace GymManagementSysytem.InfraStructure.Enities;

public class MemberSessions:BaseEntity
{
    public int MemberId { get; set; }
    public int SessionId { get; set; }
    public Member Member { get; set; } = null!;
    public Session Session { get; set; } = null!;

    public bool IsAttended { get; set; }=false;
    public DateTime BookingDate { get; set; }
}
