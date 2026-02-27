using AutoMapper;
using GymManagementSysytem.InfraStructure.Enities;
using GymMangementSystem.Domain.ViewModels.Trainers;

namespace GymMangementSystem.Domain.mapping;

public class TrainerProfile : Profile
{
    public TrainerProfile()
    {
        // Trainer to TrainerViewModel
        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(d => d.PhoneNumber, opt => opt.MapFrom(s => s.Phone))
            .ForMember(d => d.Specialization, opt => opt.MapFrom(s => s.Specialization.ToString()))
            .ForMember(d => d.TotalSessions, opt => opt.Ignore())
            .ForMember(d => d.ActiveSessions, opt => opt.Ignore());

        // TrainerViewModel to Trainer (for create/update if needed)
        CreateMap<TrainerViewModel, Trainer>()
            .ForMember(d => d.Phone, opt => opt.MapFrom(s => s.PhoneNumber));
    }
}
