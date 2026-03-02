using GymManagementSystem.Infrastructure.enums;
using GymManagementSysytem.InfraStructure.Enums;

namespace GymManagementSysytem.InfraStructure.Enities;

public class Trainer:GymUser
{
    public DateTime HireDate { get; set; }
    public Specialities Specialization { get; set; }

    public ICollection<Session> Sessions { get; set; } = [];

}
