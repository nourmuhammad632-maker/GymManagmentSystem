using GymManagmentSystem.Service.Contract;
using GymManagmentSystem.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _trainerService.GetAllAsync(ct);
            return View(result);
        }
        #endregion

        #region Details
        [HttpGet]
        public async Task<IActionResult>Details(int id,CancellationToken ct)
        {
            var trainer=await _trainerService.GetDetailsAsync(id,ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer is not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }
        #endregion

        #region Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _trainerService.CreateTrainerAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Created successfully";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(
               "",
               "Email or phone already exists");

            return View(model);
        }

        #endregion
        #region Edit
        [HttpGet]
        public async Task<IActionResult>Edit(int id,CancellationToken ct =default)
        {
            var trainer = await _trainerService.GetTrainerToUpdate(id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer cannot be updated";

                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            UpdateTrainerViewModel model,
            CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _trainerService.UpdateTrainerAsync(id, model, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer updated successfully";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                "",
                "Email or phone already exists, or trainer was not found");

            return View(model);
        }


        #endregion
        #region Delete
        // DELETE GET - CONFIRMATION
        [HttpGet]
        public async Task<IActionResult> Delete(
            int id,
            CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetDetailsAsync(id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";

                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        // DELETE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(
            int id,
            CancellationToken ct = default)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Trainer deleted successfully";
            else
                TempData["ErrorMessage"] =
                    "Trainer cannot be deleted because they have future sessions";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
