using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;

namespace MVC02.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
            
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct =default!)
        {
            var model = await _sessionService.GetAllSessionsAsync(ct);
            return View(model);

        }
    }
}
