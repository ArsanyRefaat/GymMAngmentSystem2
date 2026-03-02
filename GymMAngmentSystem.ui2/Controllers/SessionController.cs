
using global::GymManagementSystem.Domain.Interfaces;
using GymManagementSystem.Domain.Interfaces;
using GymMangementSystem.Domain.Interfaces;
using GymMangementSystem.Domain.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UpdateSessionViewModel = GymMangementSystem.Domain.Services.UpdateSessionViewModel;
namespace GymMAngmentSystem.ui2.Controllers;
[Authorize]
public class SessionController(ISessionServices sessionService, ICategoryService categoryService,
            ITrainerService trainerService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var sessions = await sessionService.GetAllSession();
        return View(sessions);
    }
    
    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0)
            return RedirectToAction(nameof(Index));

        var session = await sessionService.GetSessionById(id);

        if (session is null)
            return NotFound();

        return View(session);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateCategoriesDropDown();
        await PopulateTrainersDropDown();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSessionViewModel createSession)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesDropDown(createSession.CategoryId);
            await PopulateTrainersDropDown(createSession.TrainerId);
            return View(createSession);
        }

        var isCreated = await sessionService.CreateSession(createSession);

        if (!isCreated)
        {
            ModelState.AddModelError(string.Empty, "Faild to create sessison , Please Check Informations");
            await PopulateCategoriesDropDown(createSession.CategoryId);
            await PopulateTrainersDropDown(createSession.TrainerId);
            return View(createSession);
        }

        TempData["SuccessMessage"] = "Session Created Succuessfully!";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (id <= 0)
        {
            return RedirectToAction(nameof(Index));
        }

        var updateModel = await sessionService.GetSessionForUpdate(id);
        if (updateModel is null)
        {
            return NotFound();
        }

        await PopulateCategoriesDropDown(updateModel.CategoryId);
        await PopulateTrainersDropDown(updateModel.TrainerId);

        ViewBag.SessionId = id;

        return View(updateModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateSessionViewModel updateSession)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesDropDown(updateSession.CategoryId);
            await PopulateTrainersDropDown(updateSession.TrainerId);
            ViewBag.SessionId = id;
            return View(updateSession);
        }

        var isUpdated = await sessionService.UpdateSession(id, updateSession);

        if (!isUpdated)
        {
            ModelState.AddModelError(string.Empty, "Failed to update session. Please check the information.");
            await PopulateCategoriesDropDown(updateSession.CategoryId);
            await PopulateTrainersDropDown(updateSession.TrainerId);
            ViewBag.SessionId = id;
            return View(updateSession);
        }

        TempData["SuccessMessage"] = "Session updated successfully!";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return RedirectToAction(nameof(Index));
        }

        var session = await sessionService.GetSessionById(id);
        if (session is null)
        {
            return NotFound();
        }

        ViewBag.Id = id;
        return View(session);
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

        var isDeleted = await sessionService.RemoveSession(id);

        if (!isDeleted)
        {
            TempData["ErrorMessage"] = "Failed to delete Session";
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["SuccessMessage"] = "Session deleted successfully!";

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesDropDown(int? selectedCategoryId = null)
    {
        var categories = await categoryService.GetAllCategoriesAsync();

        // asp-items
        // option (Value=Id, Name=Name") 
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
    }

    private async Task PopulateTrainersDropDown(int? selectedTrainerId = null)
    {
        var trainers = await trainerService.GetAllTrainersAsync();

        // asp-items
        // option (Value=Id, Name=Name") 
        ViewBag.Trainers = new SelectList(trainers, "Id", "Name", selectedTrainerId);
    }
}

































































