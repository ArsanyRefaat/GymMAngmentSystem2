using GymManagementSystem.Infrastructure.Data;
using GymMangementSystem.Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Reflection.Metadata.Ecma335;

namespace GymMAngmentSystem.ui2.Controllers;
[Authorize]
public class HomeController(AnalyticsService analyticsSrtvice) :   Controller
{
    public async Task<IActionResult> Index()
    {
        var analytics= await analyticsSrtvice.GetAnalyticsDataAsync();
        return View(analytics);
    }
    
}

