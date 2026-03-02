using GymManagementSystem.Domain;
using GymMangementSystem.Domain.ViewModels.Members;
using Microsoft.AspNetCore.Http;

namespace GymMangementSystem.Domain.Interfaces;
public interface IMembersServices
{
    Task<IEnumerable<ListViewMembers>> GetAllMembers();
    Task<Result> Create(CreateMemberViewModel model, IFormFile? photoFile = null);

    Task<MemberViewModel?> GetMemberById(int id);
    Task<MemberHealthRecordViewModel?> GetMemberHealthRecordAsync(int Id);

    Task<MemberToUpdateViewModel?> GetMemberToUpdate(int id);

    Task<bool> UpdateMemberDetails(int id,MemberToUpdateViewModel member);

    Task<bool>DeleteMember(int id);


}
