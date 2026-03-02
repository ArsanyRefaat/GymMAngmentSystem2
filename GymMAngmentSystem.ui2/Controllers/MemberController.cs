using GymMangementSystem.Domain.Interfaces;
using GymMangementSystem.Domain.Services;
using GymMangementSystem.Domain.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using GymManagementSystem.Infrastructure.Enums;
using Microsoft.AspNetCore.Authorization;
using GymManagementSystem.Infrastructure.Data;

namespace GymMAngmentSystem.ui2.Controllers;
[Authorize(Roles = SeedConstants.RoleSuperAdmin)]
public class MemberController(IMembersServices membersServices) : Controller
{
    public async Task<IActionResult> Index()
    {
        var members = await membersServices.GetAllMembers();
        return View(members);
    }

    public async Task<IActionResult> Details(int id)
    {
        if(id <= 0)
        {
            return RedirectToAction(nameof(Index));
        }
        var member = await membersServices.GetMemberById(id);
        if (member is null)
        {
            return NotFound();
        }
        return View(member);
    }

    public async Task<IActionResult> HealthRecord(int id)
    {
        if (id <= 0)
        {
            return RedirectToAction(nameof(Index));
        }

        var healthRecord = await membersServices.GetMemberHealthRecordAsync(id);

        if (healthRecord is null)
            return NotFound();

        return View(healthRecord);
    }

    public IActionResult Create()
    {
        ViewBag.bloodTypes = GetBloodTypes();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMemberViewModel createMember)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.bloodTypes = GetBloodTypes();
            return View(createMember);
        }

        var result = await membersServices.Create(createMember, createMember.PhotoFile);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            ViewBag.bloodTypes = GetBloodTypes();
            return View(createMember);
        }

        TempData["SuccessMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        if (id <= 0)
        {
            return RedirectToAction(nameof(Index));
        }

        var member=await membersServices.GetMemberToUpdate(id);

        if(member is null)
        {
            return NotFound();
        }
        return View(member);
    }
    [HttpPost]      
    public async Task<IActionResult> Edit(int id, MemberToUpdateViewModel UpdateModel)
    {
        if(id<= 0)
        {
            return RedirectToAction(nameof(Index));
        }
        if (!ModelState.IsValid)
        {
            return View(UpdateModel);
        }
        var IsUpdate=await membersServices.UpdateMemberDetails(id, UpdateModel);

        if (!IsUpdate)
        {
            ModelState.AddModelError(string.Empty, "Failed to update member details.");
            return View(UpdateModel);
        }
        TempData["SuccessMessage"] = "Member details updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        if (id <= 0)
            return RedirectToAction(nameof(Index));

        ViewBag.MemberId = id;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]

    [ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (id <= 0)
        {
            return RedirectToAction(nameof(Index));
        }
        var isDeleted = await membersServices.DeleteMember(id);
        if (!isDeleted)
        {
            TempData["ErrorMessage"] = "Failed to delete member, Member has sessions";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Member deleted successfully!";

        return RedirectToAction(nameof(Index));
    }

    private List<SelectListItem> GetBloodTypes()
    {
        return Enum.GetValues(typeof(Blood))
            .Cast<Blood>()
            .Select(b => new SelectListItem
            {
                Value = ((int)b).ToString(),
                Text = b.ToString().Replace("_", " ")
            })
            .ToList();
    }
}

