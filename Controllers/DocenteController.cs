using Microsoft.AspNetCore.Mvc;

namespace ControlEscolar.Controllers
{
    public class DocenteController : Controller
    {
        public IActionResult Index()
        {
            var rol = HttpContext.Session.GetString("Rol");

            if (rol == null || rol != "Docente")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
}
