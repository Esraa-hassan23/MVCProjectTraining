using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Session;

namespace MVC02.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;

        }

        #region Read all



        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default!)
        {
            var model = await _sessionService.GetAllSessionsAsync(ct);
            return View(model);

        }
        #endregion

        #region read by id
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default!)
        {
            var session = await _sessionService.GetSessionDetailsById(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session By this Id is not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(session);

        }
        #endregion

        #region edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default!)
        {
            var session = await _sessionService.GetSessionDetailsByIdToEditAsync(id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session By this Id Is Not Exist!!";
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropDownAsync(ct);
            return View(session);

        }



        [HttpPost, ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct = default!)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _sessionService.UpdateSessionASync(id, model, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Session Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Error Happened While Updating Session");
            await PopulateDropDownAsync();
            return View(model);

        }

        private async Task PopulateDropDownAsync(CancellationToken ct = default!)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetAllTrainerAsync(ct), "Id", "Name");
        }

        #endregion

        #region create

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default!)
        {
            await PopulateDropDownAsync();
           return View(); 
        }

        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model,CancellationToken ct = default!)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _sessionService.CreateSessionAsync(model,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Error Happened Can't Create Session!!");
            await PopulateDropDownAsync();
            return View(model);

                    }

        #endregion

        #region delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default!)
        {
            var session = await _sessionService.GetSessionDetailsById(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session by this Id is not Found!!";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost,ValidateAntiForgeryToken,ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(int id , CancellationToken ct = default!)
        {
          var result =  await _sessionService.DeleteSessionAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session is deleted Successfully";
                return RedirectToAction(nameof(Index));

            }

            TempData["ErrorMessage"] = "Error Happened can't delete Session!!";
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
