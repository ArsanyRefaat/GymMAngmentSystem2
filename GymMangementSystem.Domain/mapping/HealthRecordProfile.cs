using AutoMapper;
using GymManagementSysytem.InfraStructure.Enities;
using GymMangementSystem.Domain.ViewModels.HealthRecords;

namespace GymMangementSystem.Domain.mapping;

public class HealthRecordProfile : Profile
{
    public HealthRecordProfile()
    {
        // HealthRecordViewModel to HealthRecord
        CreateMap<HealthRecordViewModel, HealthRecord>();

        // HealthRecord to HealthRecordViewModel
        CreateMap<HealthRecord, HealthRecordViewModel>();
    }
}
