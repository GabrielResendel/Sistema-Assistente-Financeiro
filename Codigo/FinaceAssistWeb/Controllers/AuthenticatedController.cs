using Microsoft.AspNetCore.Mvc;

namespace FinaceAssistWeb.Controllers
{
    public class AuthenticatedController : Controller
    {
        protected int UserId =>
        HttpContext.Session.GetInt32("UserId")
        ?? throw new UnauthorizedAccessException();
    }
}
