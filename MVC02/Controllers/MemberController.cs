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
            var member =await _MemberService.GetMemberByIdAsync(id, ct);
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
                TempData["ErrorMessage"] = "Error Happened";
                return View(model);
            }

        }

        #endregion

       
    }
}
