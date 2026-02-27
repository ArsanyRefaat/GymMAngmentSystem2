using AutoMapper;
using GymManagementSysytem.InfraStructure.Enities;
using GymMangementSystem.Domain.ViewModels.Members;

namespace GymMangementSystem.Domain.mapping;

public class MemberProfile : Profile
{
    public MemberProfile()
    {
        // Member to ListViewMembers
        CreateMap<Member, ListViewMembers>()
            .ForMember(d => d.Photo, opt => opt.MapFrom(s => s.photo))
            .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender.ToString()));

        // Member to MemberToUpdateViewModel
        CreateMap<Member, MemberToUpdateViewModel>()
            .ForMember(d => d.photo, opt => opt.MapFrom(s => s.photo))
            .ForMember(d => d.BuildingNumber, opt => opt.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.City, opt => opt.MapFrom(s => s.Address.City))
            .ForMember(d => d.Street, opt => opt.MapFrom(s => s.Address.Street));

        // CreateMemberViewModel to Member (complex mapping with nested objects)
        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(d => d.photo, opt => opt.MapFrom(s => s.Photo))
            .ForMember(d => d.CreatedAt, opt => opt.MapFrom(s => DateTime.UtcNow))
            .ForMember(d => d.Address, opt => opt.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City
            }))
            .ForMember(d => d.HealthRecord, opt => opt.MapFrom(s => new HealthRecord
            {
                Weight = s.CreateHealthRecord.Weight,
                Height = s.CreateHealthRecord.Height,
                BloodType = s.CreateHealthRecord.BloodType,
                Notes = s.CreateHealthRecord.Notes
            }));

        // Member to MemberHealthRecordViewModel
        CreateMap<Member, MemberHealthRecordViewModel>()
            .ForMember(d => d.MemberId, opt => opt.MapFrom(s => s.Id))
            .ForMember(d => d.Weight, opt => opt.MapFrom(s => s.HealthRecord.Weight))
            .ForMember(d => d.Height, opt => opt.MapFrom(s => s.HealthRecord.Height))
            .ForMember(d => d.BloodType, opt => opt.MapFrom(s => s.HealthRecord.BloodType.ToString()))
            .ForMember(d => d.Notes, opt => opt.MapFrom(s => s.HealthRecord.Notes));
    }
}
