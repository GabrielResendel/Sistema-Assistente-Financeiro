using FinaceAssistWeb.Models;
using FinaceAssistWeb.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using FinaceAssistWeb.DTO;

namespace FinaceAssistWeb.Controllers
{
    public class CategoryController : AuthenticatedController
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId <= 0) return RedirectToAction("Login", "User");

            var categories = await _categoryService.GetByUserId(userId);
            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            return View(categories);
        }

        public IActionResult Create()
        {
            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryDTO dto)
        {
           dto.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (UserId == null || UserId != dto.UserId) return RedirectToAction("Login", "User");
            if (!ModelState.IsValid)
            {
                ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
                return View(dto);
            }
            try
            {
                await _categoryService.Create(dto);
                TempData["SuccessMessage"] = "Categoria criada com sucesso!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAjax(CategoryDTO dto)
        {
            dto.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (dto.UserId <= 0)
                return Json(new { success = false, message = "Usuario nao encontrado" });

            try
            {
                await _categoryService.Create(dto);
                return Json(new { success = true, id = dto.UserId, name = dto.Name });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId <= 0) return RedirectToAction("Login", "User");

            var category = await _categoryService.GetById(id, userId);
            if (category == null) return RedirectToAction("Index");

            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CategoryDTO dto, int UserId, int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId <= 0) return RedirectToAction("Login", "User");

            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _categoryService.Update(dto, userId, id);
                TempData["SuccessMessage"] = "Categoria atualizada com sucesso!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId <= 0) return RedirectToAction("Login", "User");

            try
            {
                await _categoryService.Delete(id, userId);
                TempData["SuccessMessage"] = "Categoria deletada com sucesso!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}