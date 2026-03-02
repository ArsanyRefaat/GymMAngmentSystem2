using System.Linq;
using AutoMapper;
using GymManagementSysytem.InfraStructure.Services.Plan;
using GymManagementSysytem.InfraStructure.UOW;
using GymMangementSystem.Domain.Interfaces;
using GymMangementSystem.Domain.ViewModels.Plans;


namespace GymMangementSystem.Domain.Services;

public class PlanServices(IUnitOfWork unitOfWork, IMapper mapper) : IPlanServices
{
    public async Task<PlanViewModel>? GetPlanByIdAsync(int id)
    {
        var plan = await unitOfWork.Plans.GetAsync(P => P.Id == id);
        if (plan == null)
        {
            return null;
        }

        return mapper.Map<PlanViewModel>(plan);
    }
    
    public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync()
    {
        var plans = await unitOfWork.Plans.GetAllAsync();
        return mapper.Map<IEnumerable<PlanViewModel>>(plans);
    }

    public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model)
    {
        var plan = await unitOfWork.Plans.GetAsync(P => P.Id == id);

        var activeMemberPlan = await unitOfWork.MemberPlans.GetAsync(
            M => M.PlanId == id && M.EndDate > DateTime.UtcNow);

        if (activeMemberPlan != null)
            return false;

        if (plan == null)
            return false;

        mapper.Map(model, plan);

        await unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<UpdatePlanViewModel> GetPlanToUpdate(int id)
    {
        var plan = await unitOfWork.Plans.GetAsync(P => P.Id == id);
        if (plan == null)
        {
            return null;
        }

        return mapper.Map<UpdatePlanViewModel>(plan);
    }

    public async Task<bool> ToggleStatus(int id)
    {
        var plan = await unitOfWork.Plans.GetAsync(P => P.Id == id &&
               !P.MemberPlans.Any(M => M.EndDate > DateTime.UtcNow));


        if (plan == null)
        {
            return false;
        }

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync();

        return true;
    }
    
}
