using AutoMapper;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Services.Plan;
using GymMangementSystem.Domain.ViewModels.Plans;
using System.Numerics;

namespace GymManagementSystem.Domain.mappings;

public class PlanProfile : Profile
{
    public PlanProfile()
    {
        // Plan -> PlanViewModel
        CreateMap<PlanMember, PlanViewModel>();

        // Plan -> PlanUpdateViewModel
        CreateMap<PlanMember, UpdatePlanViewModel>();

        // PlanUpdateViewModel -> Plan (for update operations)
        CreateMap<UpdatePlanViewModel, PlanMember>()
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.MemberPlans, opt => opt.Ignore());
    }
}
