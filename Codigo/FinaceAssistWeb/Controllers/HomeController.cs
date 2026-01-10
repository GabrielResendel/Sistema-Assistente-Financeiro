using System.Diagnostics;
using FinaceAssistWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using FinaceAssistWeb.Service.Interface;
using System.Linq;

namespace FinaceAssistWeb.Controllers
{
    public class HomeController : AuthenticatedController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserService _userService;
        private readonly IRevenuesService _revenuesService;

        public HomeController(ILogger<HomeController> logger, IUserService userService, IRevenuesService revenuesService)
        {
            _logger = logger;
            _userService = userService;
            _revenuesService = revenuesService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var user = await _userService.GetById(userId.Value);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            ViewBag.UserName = user.Username;
            var revenues = await _revenuesService.GetAllRevenuesByUserId(userId.Value);
            var totalEntradas = revenues?.Sum(r => r.Value) ?? 0m;
            ViewBag.TotalEntradas = totalEntradas;
            ViewBag.TotalSaidas = 0m; // placeholder até existir Expenses
            return View();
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
