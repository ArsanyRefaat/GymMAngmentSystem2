using AutoMapper;

using GymManagementSysytem.InfraStructure.Enities;
using GymMangementSystem.Domain.ViewModels.HealthRecords;
using GymMangementSystem.Domain.ViewModels.Members;

namespace GymManagementSystem.Domain.mappings;

public class MemberProfile : Profile
{
    public MemberProfile()
    {
        // CreateMemberViewModel -> Member
        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                BuildingNumber = src.BuildingNumber,
                Street = src.Street,
                City = src.City
            }))
            .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => new HealthRecord
            {
                BloodType = src.CreateHealthRecord.BloodType,
                Height = src.CreateHealthRecord.Height,
                Weight = src.CreateHealthRecord.Weight,
                Notes = src.CreateHealthRecord.Notes,
                CreatedAt = DateTime.UtcNow
            }))
            .ForMember(dest => dest.MemberPlans, opt => opt.Ignore())
            .ForMember(dest => dest.MemberSessions, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.photo, opt => opt.Ignore())
            .ForMember(dest => dest.JoinDate, opt => opt.Ignore());

        // Member -> ListMemberViewModel
        CreateMap<Member, ListViewMembers>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

        // Member -> MemberViewModel (with custom mapping for complex fields)
        CreateMap<Member, MemberViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
            .ForMember(dest => dest.PlanName, opt => opt.Ignore())
            .ForMember(dest => dest.MemberShipSatrtDate, opt => opt.Ignore())
            .ForMember(dest => dest.MemberShipSatrtEndDate, opt => opt.Ignore());

        // Member -> MemberHealthRecordViewModel
        CreateMap<Member, MemberHealthRecordViewModel>()
            .ForMember(dest => dest.Height, opt => opt.MapFrom(src => src.HealthRecord.Height))
            .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.HealthRecord.Weight))
            .ForMember(dest => dest.BloodType, opt => opt.MapFrom(src => src.HealthRecord.BloodType))
            .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.HealthRecord.Notes));

        // Member -> MemberToUpdateViewModel
        CreateMap<Member, MemberToUpdateViewModel>()
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

        // MemberToUpdateViewModel -> Member (for update operations)
        CreateMap<MemberToUpdateViewModel, Member>()
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                BuildingNumber = src.BuildingNumber,
                Street = src.Street,
                City = src.City
            }))
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .ForMember(dest => dest.Email, opt => opt.Ignore())
            .ForMember(dest => dest.photo, opt => opt.Ignore())
            .ForMember(dest => dest.Gender, opt => opt.Ignore())
            .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.HealthRecord, opt => opt.Ignore())
            .ForMember(dest => dest.MemberPlans, opt => opt.Ignore())
            .ForMember(dest => dest.MemberSessions, opt => opt.Ignore())
            .ForMember(dest => dest.JoinDate, opt => opt.Ignore());

        // HealthRecordViewModel -> HealthRecord
        CreateMap<HealthRecordViewModel, HealthRecord>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Member, opt => opt.Ignore());

        // HealthRecord -> HealthRecordViewModel
        CreateMap<HealthRecord, HealthRecordViewModel>();
    }
}
