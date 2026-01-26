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
        private readonly IExpensesService _expensesService;
        private readonly ICategoryService _categoryService;

        public HomeController(
            ILogger<HomeController> logger,
            IUserService userService,
            IRevenuesService revenuesService,
            IExpensesService expensesService,
            ICategoryService categoryService)
        {
            _logger = logger;
            _userService = userService;
            _revenuesService = revenuesService;
            _expensesService = expensesService;
            _categoryService = categoryService;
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

            // mês atual
            var inicioMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var fimMes = inicioMes.AddMonths(1);

            var revenues = await _revenuesService.GetAllRevenuesByUserId(userId.Value);
            var totalEntradas = revenues
                .Where(r => r.Date >= inicioMes && r.Date < fimMes)
                .Sum(r => r.Value);

            var expenses = await _expensesService.GetByUserID(userId.Value);
            var despesasMes = expenses
                .Where(e => e.Date >= inicioMes && e.Date < fimMes)
                .ToList();

            var totalSaidas = despesasMes.Sum(e => e.Value);

            
            ViewBag.TotalEntradas = totalEntradas;
            ViewBag.TotalSaidas = totalSaidas;

            // dados anuais
            var anoAtual = DateTime.Now.Year;
            var entradasPorMes = new decimal[12];
            var saidasPorMes = new decimal[12];

            foreach (var r in revenues.Where(r => r.Date.Year == anoAtual))
            {
                entradasPorMes[r.Date.Month - 1] += r.Value;
            }

            foreach (var e in expenses.Where(e => e.Date.Year == anoAtual))
            {
                saidasPorMes[e.Date.Month - 1] += e.Value;
            }

            ViewBag.EntradasPorMes = entradasPorMes;
            ViewBag.SaidasPorMes = saidasPorMes;

            // Top 5 categorias por soma de gastos no mês
            var categories = await _categoryService.GetByUserId(userId.Value);
            var categoryMap = categories.ToDictionary(c => c.Id, c => c.Name);

            var top5 = despesasMes
                .GroupBy(e => e.CategoryId)
                .Select(g => new {
                    CategoryId = g.Key,
                    Total = g.Sum(x => x.Value)
                })
                .OrderByDescending(x => x.Total)
                .Take(5)
                .Select(x => new {
                    Name = categoryMap.ContainsKey(x.CategoryId) ? categoryMap[x.CategoryId] : $"Categoria #{x.CategoryId}",
                    Total = x.Total
                })
                .ToList();

            ViewBag.TopCategorias = top5;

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