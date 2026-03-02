using GymManagementSystem.Domain.Interfaces;
using GymManagementSystem.Domain.ViewModels.Trainers;
using GymManagementSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Presentation.Controllers
{
    [Authorize(Roles = SeedConstants.RoleSuperAdmin)]

    public class TrainerController(ITrainerService trainerService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var trainers = await trainerService.GetAllTrainersAsync();
            return View(trainers);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var trainer = await trainerService.GetTrainerDetailsAsync(id);
            if (trainer is null)
            {
                return NotFound();
            }

            return View(trainer);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainer)
        {
            if (!ModelState.IsValid)
            {
                return View(createTrainer);
            }

            var result = await trainerService.CreateTrainerAsync(createTrainer);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create trainer. Email or phone may already exist.");
                return View(createTrainer);
            }

            TempData["SuccessMessage"] = "Trainer created successfully!";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var trainer = await trainerService.GetTrainerForUpdateAsync(id);
            if (trainer is null)
            {
                return NotFound();
            }

            ViewBag.TrainerId = id;
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerUpdateViewModel updateTrainer)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(updateTrainer);
            }

            var result = await trainerService.UpdateTrainerAsync(id, updateTrainer);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update trainer. Email or phone may already exist.");
                return View(updateTrainer);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var trainer = await trainerService.GetTrainerDetailsAsync(id);
            if (trainer is null)
            {
                return NotFound();
            }

            ViewBag.TrainerId = id;
            return View(trainer);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                return RedirectToAction(nameof(Index));
            }

            var result = await trainerService.DeleteTrainerAsync(id);

            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to delete trainer. Trainer may have upcoming sessions.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Trainer deleted successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}

