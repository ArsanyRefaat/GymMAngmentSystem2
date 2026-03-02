using AutoMapper;
using GymManagementSysytem.InfraStructure.Enities;
using GymMangementSystem.Domain.Sessions;
using System.Linq;

namespace GymManagementSystem.Domain.mappings;

public class SessionProfile : Profile
{
    public SessionProfile()
    {
        CreateMap<Session, SessionViewModel>()
            .ForMember(d => d.StartDate,
                opt => opt.MapFrom(s => s.StartDate))
            .ForMember(d => d.EndDate,
                opt => opt.MapFrom(s => s.EndDate))
            .ForMember(d => d.TrainerName,
                opt => opt.MapFrom(s => s.Trainer.Name))
            .ForMember(d => d.CategoryName,
                opt => opt.MapFrom(s => s.Category.Name))
            .ForMember(d => d.AvailableSpots,
                opt => opt.MapFrom(s =>
                    s.Capacity - s.MemberSessions.Count()));

        CreateMap<CreateSessionViewModel, Session>()
            .ForMember(d => d.description, opt => opt.MapFrom(s => s.Description))
            .ForMember(d => d.StartDate, opt => opt.MapFrom(s => s.StartDate))
            .ForMember(d => d.EndDate, opt => opt.MapFrom(s => s.EndDate))
            .ForMember(d => d.Capacity, opt => opt.MapFrom(s => s.Capacity))
            .ForMember(d => d.CategoryId, opt => opt.MapFrom(s => s.CategoryId))
            .ForMember(d => d.TrainerId, opt => opt.MapFrom(s => s.TrainerId))
            .ReverseMap();

        // Map from Session entity to UpdateSessionViewModel (for editing)
        CreateMap<Session, Services.UpdateSessionViewModel>()
            .ForMember(d => d.Description, opt => opt.MapFrom(s => s.description))
            .ForMember(d => d.Capacity, opt => opt.MapFrom(s => s.Capacity))
            .ForMember(d => d.StartDate, opt => opt.MapFrom(s => s.StartDate))
            .ForMember(d => d.EndDate, opt => opt.MapFrom(s => s.EndDate))
            .ForMember(d => d.CategoryId, opt => opt.MapFrom(s => s.CategoryId))
            .ForMember(d => d.TrainerId, opt => opt.MapFrom(s => s.TrainerId));

        // Map from UpdateSessionViewModel back to Session entity (for updates)
        CreateMap<Services.UpdateSessionViewModel, Session>()
            .ForMember(d => d.description, opt => opt.MapFrom(s => s.Description))
            .ForMember(d => d.Capacity, opt => opt.MapFrom(s => s.Capacity))
            .ForMember(d => d.StartDate, opt => opt.MapFrom(s => s.StartDate))
            .ForMember(d => d.EndDate, opt => opt.MapFrom(s => s.EndDate))
            .ForMember(d => d.CategoryId, opt => opt.MapFrom(s => s.CategoryId))
            .ForMember(d => d.TrainerId, opt => opt.MapFrom(s => s.TrainerId))
            .ForMember(d => d.UpdatedAt, opt => opt.MapFrom(s => DateTime.UtcNow))
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.CreatedAt, opt => opt.Ignore())
            .ForMember(d => d.Category, opt => opt.Ignore())
            .ForMember(d => d.Trainer, opt => opt.Ignore())
            .ForMember(d => d.MemberSessions, opt => opt.Ignore());
    }
}