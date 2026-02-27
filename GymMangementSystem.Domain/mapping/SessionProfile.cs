using AutoMapper;
using GymManagementSysytem.InfraStructure.Enities;
using GymMangementSystem.Domain.Services;
using GymMangementSystem.Domain.Sessions;

namespace GymMangementSystem.Domain.mapping;

public class SessionProfile:Profile
{
    public SessionProfile()
    {
        CreateMap<Session, SessionViewModel>().ForMember(
            d => d.TrainerName, opt => opt.MapFrom(s => s.Trainer.Name))
            .ForMember(d => d.CategoryName, 
            opt => opt.MapFrom(s => s.Category.Name))
            .ForMember(d => d.AvalibleSpots,
            opt => opt.MapFrom(s => s.Capacity - s.MemberSessions.Count)); 

        CreateMap<CreateSessionViewModel, Session>().ReverseMap();

        CreateMap<UpdateSessionViewModel, Session>();

    }
}
