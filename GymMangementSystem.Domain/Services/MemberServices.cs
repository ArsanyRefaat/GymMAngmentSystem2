using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Interfaces;
using GymManagementSysytem.InfraStructure.UOW;
using GymMangementSystem.Domain.Interfaces;
using GymMangementSystem.Domain.ViewModels.Members;
using System.Numerics;

namespace GymMangementSystem.Domain.Services;

public class MemberServices(IUnitOfWork unitOfWork) : IMembersServices
{
    public async Task<bool> Create(CreateMemberViewModel model)
    {
        var member = await unitOfWork.Members.GetAsync(m => m.Email == model.Email || m.Phone == model.Phone);
        if (member is not null)
        {
            return false;
        }

        var newMember = new Member
        {
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone,
            photo = model.Photo,
            CreatedAt = DateTime.UtcNow,
            Gender = model.Gender,

            Address = new Address
            {
                BuildingNumber = model.BuildingNumber,
                Street = model.Street,
                City = model.City
            },

            HealthRecord = new HealthRecord
            {
                Weight = model.CreateHealthRecord.Weight,
                Height = model.CreateHealthRecord.Height,
                BloodType = model.CreateHealthRecord.BloodType,
                Notes = model.CreateHealthRecord.Notes,
            },
        };

        await unitOfWork.Members.AddAsync(newMember);

        await unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<ListViewMembers>> GetAllMembers()
    {
        var members = await unitOfWork.Members.GetAllAsync();
        return members.Select(m => new ListViewMembers
        {
            Id = m.Id,
            Name = m.Name,
            Photo = m.photo,
            Email = m.Email,
            Phone = m.Phone,
        });
    }

    public async Task<MemberViewModel?> GetMemberById(int id)
    {
        var member = await unitOfWork.Members.GetAsync(m => m.Id == id, m => m.MemberPlans);
        if (member is null)
        {
            return null;
        }
        var Memberplan= member.MemberPlans.FirstOrDefault(
            m=>m.MemberId==id&&DateTime.UtcNow<m.EndDate);

        var Plan=await unitOfWork.Members.GetAsync(p=>p.Id==Memberplan.Id);
        return new MemberViewModel
        {
            Id = member.Id,
            Name = member.Name,
            photo = member.photo,
            Email = member.Email,
            Phone = member.Phone,
            Gender = member.Gender.ToString(),
            DateOfBirth = member.DateOfBirth,

            MemberShipSatrtDate = Memberplan.StartDate.ToString(),
            MemberShipSatrtEndDate = Memberplan.EndDate.ToString(),
            PlanName = Plan!.Name,

            Address=$"{member.Address.BuildingNumber}-{member.Address.Street}-{member.Address.City}"



        };
    }

    public async Task<MemberHealthRecordViewModel?> GetMemberHealthRecordAsync(int Id)
    {
        var members = await unitOfWork.Members.GetAsync(m => m.Id == Id, m => m.HealthRecord);
        if (members is null)
        {
            return null;
        }
        return new MemberHealthRecordViewModel
        {
            MemberId = members.Id,
            Weight = members.HealthRecord.Weight,
            Height = members.HealthRecord.Height,
            BloodType = members.HealthRecord.BloodType.ToString(), 
            Notes = members.HealthRecord.Notes
        };
    }

    public async Task<MemberToUpdateViewModel?> GetMemberToUpdate(int id)
    {
        var member = await unitOfWork.Members.GetAsync(m => m.Id == id);
        if (member is null)
        {
            return null;
        }
        return new MemberToUpdateViewModel
        {
            Name = member.Name,
            photo = member.photo,
            Email = member.Email,
            Phone = member.Phone,
            BuildingNumber = member.Address.BuildingNumber,
            City = member.Address.City,
            Street = member.Address.Street

        
        };
    }
    public async Task<bool> UpdateMemberDetails(int id, MemberToUpdateViewModel memberupdate)
    {
        var existingMember = await unitOfWork.Members.GetAsync(m => m.Id == id);
        if (existingMember is null)
        {
            return false;
        }
        if(!await IsEmailUnique(memberupdate.Email,id))
            return false;
        if (!await IsPhoneUnique(memberupdate.Phone, id))
            return false;

        existingMember.Email = memberupdate.Email;
        existingMember.Phone = memberupdate.Phone;
        existingMember.Address.BuildingNumber =memberupdate.BuildingNumber;
        existingMember.Address.City = memberupdate.City;
        existingMember.Address.Street = memberupdate.Street;

        unitOfWork.Members.UpdateAsync(existingMember);

        await unitOfWork.SaveChangesAsync();
        return true;
    }
    public async Task<bool> DeleteMember(int id)
    {
        var existingMember = await unitOfWork.Members.GetAsync(m => m.Id == id&& m.MemberSessions
        .Any(ms=>ms.Session.StartDate>DateTime.UtcNow));
        if (existingMember is null)
        {
            return false;
        }

        await unitOfWork.Members.DeleteAsync(id);
        return true;
    }

    private async Task<bool> IsEmailUnique(string email, int memberId)
    {
        var member = await unitOfWork.Members.GetAsync(m => m.Id != memberId && m.Email == email);
        return member == null;
    }


    private async Task<bool> IsPhoneUnique(string phone, int memberId) {
        var member = await unitOfWork.Members.GetAsync(m => m.Id != memberId && m.Phone == phone);
        return member == null;
    }


}
