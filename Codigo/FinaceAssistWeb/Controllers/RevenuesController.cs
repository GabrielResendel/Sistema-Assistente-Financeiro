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
        private readonly ICategoryService _categoryService;
        public RevenuesController(IRevenuesService revenuesService, ICategoryService categoryService)
        {
            _revenuesService = revenuesService;
            _categoryService = categoryService;
        }

       

        public async Task<IActionResult> Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId <= 0) return RedirectToAction("Login", "User");

            var revenue = await _revenuesService.GetRevenuesById(id, userId);
            if (revenue == null) return RedirectToAction("Index", new { userId });

            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            ViewBag.Categories = await _categoryService.GetByUserId(userId);
            return View(revenue);
        }

        public async Task<IActionResult> RevenuesCreate()
        {
            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            ViewBag.Categories = userId > 0
                ? await _categoryService.GetByUserId(userId)
                : new List<FinaceAssistWeb.Models.Category>();
            return View();
        }

        public async Task<IActionResult> Index(int userId)
        {
            var IdUser = HttpContext.Session.GetInt32("UserId");
            if (IdUser == null || IdUser != userId)
                return RedirectToAction("Login", "User");

            var revenues = await _revenuesService.GetAllRevenuesByUserId(userId);
            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            return View(revenues);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RevenuesCreate(RevenuesDTO dto)
        {
            dto.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (UserId == null || UserId != dto.UserId)
                return RedirectToAction("Login", "User");

            if (!ModelState.IsValid)
            {
                ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
                ViewBag.Categories = await _categoryService.GetByUserId(dto.UserId);
                return View(dto);
            }

            try
            {
                await _revenuesService.CreateRevenues(dto);
                TempData["SuccessMessage"] = "Receita criada com sucesso!";
                return RedirectToAction("Index", new { userId = dto.UserId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
                ViewBag.Categories = await _categoryService.GetByUserId(dto.UserId);
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRevenue(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0) return RedirectToAction("Login", "User");

            try
            {
                await _revenuesService.DeleteRevenues(userId, id);
                TempData["SuccessMessage"] = "Receita deletada com sucesso!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Index", new { userId });
        }

       
   
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RevenuesDTO dto, int id)
        {
            dto.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (dto.UserId <= 0) return RedirectToAction("Login", "User");

            if (!ModelState.IsValid)
            {
                ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
                ViewBag.Categories = await _categoryService.GetByUserId(dto.UserId);
                return View(dto);
            }

            try
            {
                await _revenuesService.EditRevenues(dto, dto.UserId, id);
                TempData["SuccessMessage"] = "Receita atualizada com sucesso!";
                return RedirectToAction("Index", new { userId = dto.UserId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
                ViewBag.Categories = await _categoryService.GetByUserId(dto.UserId);
                return View(dto);
            }
        }
    }
}