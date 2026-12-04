using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;

namespace MVC02.Controllers
{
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
    }
}
