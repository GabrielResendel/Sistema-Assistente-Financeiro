using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace FinaceAssistWeb.Controllers
{
    public class RevenuesController : AuthenticatedController
    {
        private readonly IRevenuesService _revenuesService;
        public RevenuesController(IRevenuesService revenuesService)
        {
            _revenuesService = revenuesService;
        }
        public IActionResult Revenues()
        {
            return View();
        }

        public IActionResult RevenuesCreate()
        {
            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            return View();
        }

        public async Task<IActionResult> Index(int userId)
        {
            var IdUser = HttpContext.Session.GetInt32("UserId");
            if (IdUser == null || IdUser != userId)
            {
                return RedirectToAction("Login", "User"); ;
            }
            
            var revenues = await _revenuesService.GetAllRevenuesByUserId(userId);
            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            return View(revenues);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RevenuesCreate (RevenuesDTO dto)
        {
            dto.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if(UserId == null || UserId != dto.UserId)
            {
                return RedirectToAction("Login", "User"); ;
            }
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            try
            {
                await _revenuesService.CreateRevenues (dto);
                TempData["SuccessMessage"] = "Receita criada com sucesso!";
                return RedirectToAction("Index", new { userId = dto.UserId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }
    }
}
