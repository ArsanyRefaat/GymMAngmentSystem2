using GymMangementSystem.Domain.Interfaces;
using GymMangementSystem.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymMAngmentSystem.ui2.Controllers;

public class MemberController(IMembersServices membersServices ) : Controller
{
    public async Task<IActionResult> Index()
    {
        var members=await membersServices.GetAllMembers();
        return View(members);
    }
}
