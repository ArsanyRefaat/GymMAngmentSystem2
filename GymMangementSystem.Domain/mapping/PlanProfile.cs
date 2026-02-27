using AutoMapper;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Services.Plan;
using GymMangementSystem.Domain.ViewModels.Plans;

namespace GymMangementSystem.Domain.mapping;

public class PlanProfile : Profile
{
    public PlanProfile()
    {
        // PlanMember to PlanViewModel
        CreateMap<PlanMember, PlanViewModel>();

        // PlanMember to UpdatePlanViewModel
        CreateMap<PlanMember, UpdatePlanViewModel>();

        // UpdatePlanViewModel to PlanMember
        CreateMap<UpdatePlanViewModel, PlanMember>();
    }
}
