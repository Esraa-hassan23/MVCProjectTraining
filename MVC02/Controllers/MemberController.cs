using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;
using MVC02.ViewModels;



namespace MVC02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _MemberService;

        public MemberController (IMemberService MemberService)
        {
            _MemberService = MemberService;
        }

        #region index

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default!)
        {
            var allMembers =await _MemberService.GetAllMemberAsync(ct);

            return View(allMembers);
            
        }

        #endregion

        #region Details

        [HttpGet]

        public async Task<IActionResult> Details(int id , CancellationToken ct = default!)
        {
            var member =await _MemberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        #endregion

        #region Create
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct) => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create (CreateMemberViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model); 

            var isMemberAdded =await _MemberService.CreateMemberASync(model, ct);
            if (isMemberAdded)
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
                return RedirectToAction(nameof(Index), model);
            }
            else
            {
                ModelState.AddModelError("", "Member Failed to be Added");
                return View(model);
            }

        }

        #endregion

        #region Update

        [HttpGet]
        public async Task <IActionResult> Edit([FromRoute] int id ,CancellationToken ct= default!)
        {
            var viewModel = await _MemberService.GetMemberToUpdateAsync(id, ct);
            if (viewModel is null)
            {
                TempData["ErrorMessage"] = "Member By this Id is Not Found!";
                return RedirectToAction(nameof(Index));

            }
            else 
            {
                TempData["SuccessMessage"] = "Member is Found Successfully";
                return View(viewModel);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Edit ([FromRoute] int id , EditMemberViewModel viewModel,CancellationToken ct = default !)
        {
            if (!ModelState.IsValid) return View(viewModel);

            if(await _MemberService.UpdateMemberAsync(id, viewModel, ct))
            {
                TempData["SuccessMessage"] = "Member Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Member Can't be Updated");
                return View(viewModel);
            }

        }

        #endregion

        #region delete

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id , CancellationToken ct = default!)
        {
            var member =await _MemberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member By this Id is Not Found";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["SuccessMessage"] = "Member is Found Successfully";
                return View(member);


            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute]int id , CancellationToken ct = default!)
        {
          var isDeleted =  await _MemberService.RemoveMemberAsync(id, ct);
            if (!isDeleted)
            {
                TempData["ErrorMessage"] = "Member Failed to be deleted!";
            }
            else
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            }
            return RedirectToAction(nameof(Index));

        }
        #endregion


    }
}
