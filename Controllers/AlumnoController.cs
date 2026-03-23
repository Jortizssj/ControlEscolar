using Microsoft.AspNetCore.Mvc;

namespace ControlEscolar.Controllers
{
    public class AlumnoController : Controller
    {
        public IActionResult Index()
        {
            var rol = HttpContext.Session.GetString("Rol");

            if (rol == null || rol != "Alumno")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
}
