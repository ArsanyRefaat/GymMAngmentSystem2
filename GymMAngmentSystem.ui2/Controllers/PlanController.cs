
using GymManagementSystem.Infrastructure.Data;
using GymMangementSystem.Domain.Interfaces;
using GymMangementSystem.Domain.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymMAngmentSystem.ui2.Controllers;

[Authorize]

public class PlanController(IPlanServices planService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var plans = await planService.GetAllPlansAsync();
        return View(plans);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0)
            return RedirectToAction(nameof(Index));

        var plan = await planService.GetPlanByIdAsync(id);

        if (plan is null)
            return NotFound();

        return View(plan);
    }

    public async Task<IActionResult> Edit(int id)
    {
        if (id <= 0)
            return RedirectToAction(nameof(Index));

        var plan = await planService.GetPlanToUpdate(id);
        // call db plan can be updated or not
        if (plan is null)
            return NotFound();

        ViewBag.Id = id;
        return View(plan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> Edit(int id, UpdatePlanViewModel updatePlan)
    {
        if (id <= 0) return RedirectToAction(nameof(Index));

        if (!ModelState.IsValid)
        {
            ViewBag.Id = id;
            return View(updatePlan);
        }

        var isUpdated = await planService.UpdatePlanAsync(id, updatePlan);

        if (!isUpdated)
        {
            ModelState.AddModelError(string.Empty, "failed to update plan , plan may have active memberships");
            ViewBag.Id = id;
            return View(updatePlan);
        }

        TempData["SuccessMessage"] = "Plan Updated Successufully";

        return RedirectToAction(nameof(Index));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> ToogleStatus(int id)
    {
        if (id <= 0) return RedirectToAction(nameof(Index));

        var isToogled = await planService.ToggleStatus(id);

        if (!isToogled)
        {
            TempData["FaildMessage"] = "Failed to toogle Plan status , plan may have active memberships";
        }

        else
        {
            TempData["SuccessMessage"] = "Plan Status Updated Succesffully!";
        }

        return RedirectToAction(nameof(Index));
    }
}
