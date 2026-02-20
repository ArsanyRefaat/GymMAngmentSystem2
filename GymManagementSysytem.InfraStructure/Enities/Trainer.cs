using GymManagementSysytem.InfraStructure.Enums;

namespace GymManagementSysytem.InfraStructure.Enities;

public class Trainer:GymUser
{
    public DateTime HireDate { get; set; }
    public specialization Specialization { get; set; }

    public ICollection<Session> Sessions { get; set; } = [];

}
