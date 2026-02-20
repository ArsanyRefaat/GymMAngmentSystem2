using GymManagementSystem.Infrastructure.Enums;
namespace GymManagementSysytem.InfraStructure.Enities;

public class HealthRecord : BaseEntity
{
    public decimal Weight { get; set; }
    public decimal Height { get; set; }
    public string? Notes { get; set; }
    public Blood BloodType { get; set; }

    public Member Member { get; set; } = null!;

}
