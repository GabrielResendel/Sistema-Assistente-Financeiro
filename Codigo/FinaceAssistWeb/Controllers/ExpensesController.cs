using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Service.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace FinaceAssistWeb.Controllers
{
    public class ExpensesController : AuthenticatedController
    {
        private readonly IExpensesService _expensesService;
        private readonly ICategoryService _categoryService;
        public ExpensesController(IExpensesService expensesService, ICategoryService categoryService)
        {
            _expensesService = expensesService;
            _categoryService = categoryService;
        }



        public async Task<IActionResult> Edit(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId <= 0) return RedirectToAction("Login", "User");

            var expense = await _expensesService.GetById(id, userId);
            if (expense == null) return RedirectToAction("Index", new { userId });

            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            ViewBag.Categories = await _categoryService.GetByUserId(userId);

            var dto = new ExpensesDTO
            {
                UserId = userId,
                CategoryId = expense.CategoryId,
                Value = expense.Value,
                TypeExit = expense.TypeExit,
                Date = expense.Date,
                Description = expense.Description
            };

            ViewBag.EditId = expense.Id;
            return View(dto);
        }
        public async Task<IActionResult> Index(int userId)
        {
            var IdUser = HttpContext.Session.GetInt32("UserId");
            if (IdUser == null || IdUser != userId)
                return RedirectToAction("Login", "User");

            var expenses = await _expensesService.GetByUserID(userId);
            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            return View(expenses);
        }

        public async Task<IActionResult> ExpensesCreate()
        {
            ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            ViewBag.Categories = userId > 0
                ? await _categoryService.GetByUserId(userId)
                : new List<FinaceAssistWeb.Models.Category>();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExpensesCreate(ExpensesDTO dto)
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
                await _expensesService.CreateExpenses(dto);
                TempData["SuccessMessage"] = "Despesa criada com sucesso!";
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
        public async Task<IActionResult> DeleteExpenses(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0) return RedirectToAction("Login", "User");

            try
            {
                await _expensesService.DeleteExpenses(userId, id);
                TempData["SuccessMessage"] = "Despesa deletada com sucesso!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Index", new { userId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ExpensesDTO dto, int id)
        {
            dto.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (dto.UserId == 0) return RedirectToAction("Login", "User");

            if (!ModelState.IsValid)
            {
                ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
                ViewBag.Categories = await _categoryService.GetByUserId(dto.UserId);
                ViewBag.EditId = id;
                return View(dto);
            }

            try
            {
                await _expensesService.UpdateExpenses(dto, id, dto.UserId);
                TempData["SuccessMessage"] = "Despesa atualizada com sucesso!";
                return RedirectToAction("Index", new { userId = dto.UserId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.UserName = HttpContext.Session.GetString("UserName") ?? "Usuário";
                ViewBag.Categories = await _categoryService.GetByUserId(dto.UserId);
                ViewBag.EditId = id;
                return View(dto);
            }
        }


    }
}