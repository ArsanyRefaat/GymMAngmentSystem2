using GymMangementSystem.Domain.ViewModels.Members;

namespace GymMangementSystem.Domain.Interfaces;
public interface IMembersServices
{
    Task<IEnumerable<ListViewMembers>> GetAllMembers();
    Task <bool> Create(CreateMemberViewModel model);

    Task<MemberViewModel?> GetMemberById(int id);
    Task<MemberHealthRecordViewModel?> GetMemberHealthRecordAsync(int Id);

    Task<MemberToUpdateViewModel?> GetMemberToUpdate(int id);

    Task<bool> UpdateMemberDetails(int id,MemberToUpdateViewModel member);

    Task<bool>DeleteMember(int id);


}
