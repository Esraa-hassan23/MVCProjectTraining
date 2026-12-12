using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC02.Models;
using MVC02.Services.Interfaces;

namespace MVC02.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnalyticService _analyticService;

        public HomeController(ILogger<HomeController> logger , IAnalyticService analyticService)
        {
            _logger = logger;
           _analyticService = analyticService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default!)
        {
            return View( await _analyticService.GetAnalyticDataAsync(ct));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
