namespace GymManagementSysytem.InfraStructure.Enities;

public class Session : BaseEntity
{
    public String description { get; set; } = null!;
    public int Capacity { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public ICollection<MemberSessions> MemberSessions { get; set; } = [];
    public int TrainerId { get; set; }
    public Trainer Trainer { get; set; } = null!;
}
