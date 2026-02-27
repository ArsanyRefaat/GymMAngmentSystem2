namespace GymManagementSysytem.InfraStructure.Services.Plan;

public class PlanViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public string Description { get; set; } = null!;

    public int DurationInDays { get; set; }

    public bool IsActive { get; set; }

}
