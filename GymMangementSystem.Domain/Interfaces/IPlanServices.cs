using GymManagementSysytem.InfraStructure.Services.Plan;
using GymMangementSystem.Domain.ViewModels.Plans;

namespace GymMangementSystem.Domain.Interfaces;

public interface IPlanServices
{
   Task<PlanViewModel?> GetPlanByIdAsync(int id);
    Task<IEnumerable<PlanViewModel>> GetAllPlansAsync();
    Task<UpdatePlanViewModel> GetPlanToUpdate(int id);
    Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updated);


    Task<bool> ToggleStatus(int id);
}
