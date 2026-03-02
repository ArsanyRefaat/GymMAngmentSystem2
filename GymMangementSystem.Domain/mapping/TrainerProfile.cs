using AutoMapper;
using GymManagementSystem.Domain.ViewModels.Trainers;

using GymManagementSysytem.InfraStructure.Enities;

namespace GymManagementSystem.Domain.mappings;

public class TrainerProfile : Profile
{
    public TrainerProfile()
    {
        // CreateTrainerViewModel -> Trainer
        CreateMap<CreateTrainerViewModel, Trainer>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
            .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Specialist))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                BuildingNumber = src.BuildingNumber,
                Street = src.Street,
                City = src.City
            }))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Sessions, opt => opt.Ignore())
            .ForMember(dest => dest.HireDate, opt => opt.Ignore());

        // Trainer -> TrainerListViewModel
        CreateMap<Trainer, TrainerListViewModel>()
            .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Specialization.ToString()));

        // Trainer -> TrainerDetailsViewModel
        CreateMap<Trainer, TrainerDetailsViewModel>()
            .ForMember(dest => dest.Specialist, opt => opt.MapFrom(src => src.Specialization.ToString()))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

        // Trainer -> TrainerUpdateViewModel
        CreateMap<Trainer, TrainerUpdateViewModel>()
            .ForMember(dest => dest.Specialist, opt => opt.MapFrom(src => src.Specialization))
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

        // TrainerUpdateViewModel -> Trainer (for update operations - only updates specific fields)
        CreateMap<TrainerUpdateViewModel, Trainer>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.Specialization, opt => opt.MapFrom(src => src.Specialist))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                BuildingNumber = src.BuildingNumber,
                Street = src.Street,
                City = src.City
            }))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore())
            .ForMember(dest => dest.Gender, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Sessions, opt => opt.Ignore())
            .ForMember(dest => dest.HireDate, opt => opt.Ignore());
    }
}
