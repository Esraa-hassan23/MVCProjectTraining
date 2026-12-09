using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Trainer;

namespace MVC02.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;
        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        #region read
        public async Task<IActionResult> Index(CancellationToken ct = default!) => View(await _trainerService.GetAllTrainersAsync(ct));

        public async Task<IActionResult> Details([FromRoute] int id , CancellationToken ct = default!)
        {
            var trainer = await _trainerService.GetTrainerDetailsByIdAsync(id, ct);

            if(trainer is null)
            {
                TempData["ErrorMessage"] = "No Trainer Found by this Id";
                return RedirectToAction(nameof(Index));
            }


            return View(trainer);
        }


        #endregion

        #region Create 
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default!) => View();


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model , CancellationToken ct= default!)
        {
            if (!ModelState.IsValid) return View(model);

           var isTrainerAdded = await _trainerService.CreateTrainerAsync(model, ct);
            if (!isTrainerAdded)
            {
                ModelState.AddModelError("", "Error happend while adding the trainer");
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer Added Successfully";
            return RedirectToAction(nameof(Index));
        }


        #endregion

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id , CancellationToken ct = default!)
        {
          var model = await  _trainerService.GetTrainerToEditByIdAsync(id, ct);
            if(model is null)
            {
                TempData["ErrorMessage"] = "No Trainer Found by this Id";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id , EditTainerViewModel model , CancellationToken ct = default!)
        {
            if (!ModelState.IsValid) return View(model);

            var isUpdated = await _trainerService.UpdateTrainerAsync(id, model, ct);

            if (!isUpdated)
            {
                ModelState.AddModelError(string.Empty, "Failed to Updated Trainer Details!");
                return View(model);
            }
            TempData["SuccessMessage"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));

        }

        #endregion

    }
}
