using AutoMapper;
using GymManagementSystem.Domain;
using GymManagementSystem.Domain.Interfaces;
using GymManagementSystem.Domain.Services;
using GymManagementSysytem.InfraStructure.Enities;
using GymManagementSysytem.InfraStructure.Services.UOW;
using GymManagementSysytem.InfraStructure.UOW;
using GymMangementSystem.Domain.Interfaces;
using GymMangementSystem.Domain.ViewModels.Members;
using Microsoft.AspNetCore.Http;
using System.Numerics;

namespace GymMangementSystem.Domain.Services;

public class MemberServices(IUnitOfWork unitOfWork, IMapper mapper, IAttachmentService attachmentService) : IMembersServices
{
    public async Task<Result> Create(CreateMemberViewModel model, IFormFile? photoFile = null)
    {
        bool isEmailExist = await unitOfWork.Members.GetAnyAsync(m => m.Email == model.Email);

        if (isEmailExist)
        {
            return new Result { Success = false, Message = "Email Already Exist" };
        }

        bool isPhoneExist = await unitOfWork.Members.GetAnyAsync(m => m.Phone == model.Phone);

        if (isPhoneExist)
        {
            return new Result { Success = false, Message = "Phone Already Exist" };
        }

        string? photoFileName = null;

        if (photoFile != null && photoFile.Length > 0)
        {
            photoFileName = await attachmentService.UploadAsync(photoFile, "members");

            if (photoFileName == null)
            {
                return new Result { Success = false, Message = "Failed to upload photo. Please check the file size and format." };
            }
        }

        var newMember = mapper.Map<Member>(model);
        newMember.photo = photoFileName;

        try
        {
            await unitOfWork.Members.AddAsync(newMember);
            await unitOfWork.SaveChangesAsync();
        }
        catch
        {
            // Delete uploaded photo if member creation failed
            if (photoFileName != null)
            {
                await attachmentService.DeleteAsync(photoFileName, "members");
            }
            throw;
        }

        return new Result { Success = true, Message = "Member Created Successfully" };
    }

    

    public async Task<IEnumerable<ListViewMembers>> GetAllMembers()
    {
        var members = await unitOfWork.Members.GetAllAsync();
        return mapper.Map<IEnumerable<ListViewMembers>>(members);
    }

    public async Task<MemberViewModel?> GetMemberById(int id)
    {
        var member = await unitOfWork.Members.GetAsync(m => m.Id == id,
             m => m.MemberPlans);

        if (member is null)
            return null;

        MemberPlans? memberPlan = member.MemberPlans.FirstOrDefault(
            m => m.MemberId == id && DateTime.UtcNow < m.EndDate);

        PlanMember? plan = null;

        if (memberPlan is not null)
        {
            plan = await unitOfWork.Plans.GetAsync(p => p.Id == memberPlan.PlanId);
        }

        var memberViewModel = mapper.Map<MemberViewModel>(member);
        memberViewModel.PlanName = plan?.Name;
        memberViewModel.MemberShipSatrtDate = memberPlan?.StartDate.ToShortDateString();
        memberViewModel.MemberShipSatrtEndDate = memberPlan?.EndDate.ToShortDateString();

        return memberViewModel;
    }

    public async Task<MemberHealthRecordViewModel?> GetMemberHealthRecordAsync(int Id)
    {
        var members = await unitOfWork.Members.GetAsync(m => m.Id == Id, m => m.HealthRecord);
        if (members is null)
        {
            return null;
        }
        return mapper.Map<MemberHealthRecordViewModel>(members);
    }

    public async Task<MemberToUpdateViewModel?> GetMemberToUpdate(int id)
    {
        var member = await unitOfWork.Members.GetAsync(m => m.Id == id);
        if (member is null)
        {
            return null;
        }
        return mapper.Map<MemberToUpdateViewModel>(member);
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
        // First check if member exists
        var existingMember = await unitOfWork.Members.GetAsync(m => m.Id == id, m => m.MemberSessions);
        
        if (existingMember is null)
        {
            return false;
        }

        // Check if member has future sessions
        bool hasFutureSessions = existingMember.MemberSessions
            .Any(ms => ms.Session.StartDate > DateTime.UtcNow);

        if (hasFutureSessions)
        {
            return false;
        }

        await unitOfWork.Members.DeleteAsync(id);
        await unitOfWork.SaveChangesAsync();
        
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
