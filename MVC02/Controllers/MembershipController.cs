using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Membership;

namespace MVC02.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService ;
        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        #region readAll
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default!) => View( await _membershipService.GetAllMembershipsAsync(ct));

        #endregion

        #region create 
        [HttpGet]
        public async Task<IActionResult> Create(int? id ,CancellationToken ct = default!)
        {
            await PopulateDropDownAsync(ct);
            return View(new CreateMembershipViewModel() { MemberId = id ?? 0, StartDate = DateTime.Now });

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct = default!)
        {
            if (ModelState.IsValid)
            {

                var result = await _membershipService.CreateMembershipAsync(model, ct);

                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Error Happened while Creating Membrship");
            
            }

            await PopulateDropDownAsync(ct);
            return View(model);
        }


        private async Task PopulateDropDownAsync(CancellationToken ct =default!)
        {
            ViewBag.Members = new SelectList(await _membershipService.LoadMemberSelectListAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipService.LoadPlanSelectListAsync(ct), "Id", "Name");

        }
        #endregion

        #region Cancel 

        public async Task<IActionResult> Cancel(int memberId , CancellationToken ct = default!)
        {
            var result = await _membershipService.CancelMembershipAsync(memberId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership Canceled  Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Cancel Membership!";
            }

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
