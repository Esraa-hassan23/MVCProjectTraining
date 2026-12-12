using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities;
using MVC02.Interfaces;
using MVC02.Repository;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Plan;

namespace MVC02.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _PlanService;
        private readonly IMemberShipRepository _MemberShipRepo;

       public PlanController(IPlanService planService, IMemberShipRepository membershipRepository)
        {
            _PlanService = planService;
            _MemberShipRepo = membershipRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var planViewModel =await _PlanService.GetAllPlansAsync(ct);

            return View(planViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var planViewModel = await _PlanService.FindPlanViewModelByIdAsync(id, ct);

            if(planViewModel is null)
            {
                TempData["ErrorMessage"] = "This Plan Can NOt be edited!!!";
                return RedirectToAction(nameof(Index));
            }
           
            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id , UpdatedPlanViewModel updatedPlan , CancellationToken ct)
        {
            if (!ModelState.IsValid) { return View(updatedPlan); }

            var planViewModel =await _PlanService.FindPlanViewModelByIdAsync(id, ct);

            if(planViewModel is null)
            {
                TempData["ErrorMessage"] = "This Plan Can NOt be edited!!!";
                return RedirectToAction(nameof(Index));
            }

            if(await _PlanService.UpdatePlanViewModelAsync(id, updatedPlan, ct))
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Error happened while updating the Plan ");
                return View(updatedPlan);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggelStatus (int id , CancellationToken ct)
        {
            if (await _PlanService.ToggelPlanStatus(id, ct))
            {
                TempData["SuccessMessage"] = "Plan status changed Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan status Failed to be updated";
            }

                return RedirectToAction(nameof(Index));
        }
    }
}
