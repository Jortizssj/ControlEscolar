using Microsoft.AspNetCore.Mvc;

namespace ControlEscolar.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            var rol = HttpContext.Session.GetString("Rol");

            if (rol == null || rol != "Administrador")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
}
