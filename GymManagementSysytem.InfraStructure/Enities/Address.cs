using Microsoft.EntityFrameworkCore;

namespace GymManagementSysytem.InfraStructure.Enities;

public class Address
{
    public int BuildingNumber { get; set; }
    public string Street { get; set; } = null!;
    public string City { get; set; } = null!;
}
