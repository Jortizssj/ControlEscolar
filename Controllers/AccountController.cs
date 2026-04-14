using ControlEscolar.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ControlEscolar.Controllers
{
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;

        public AccountController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT u.id_usuario, r.nombre_rol, u.id_persona_fk
                                 FROM Usuarios u
                                 INNER JOIN Roles r ON u.id_rol_fk = r.id_rol
                                 WHERE u.username = @username AND u.password = @password";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@username", model.Username);
                cmd.Parameters.AddWithValue("@password", model.Password);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string rol = reader["nombre_rol"].ToString();

                    HttpContext.Session.SetString("Rol", rol);
                    HttpContext.Session.SetString("IdPersona", reader["id_persona_fk"].ToString());

                    if (rol == "Administrador")
                        return RedirectToAction("Index", "Admin");

                    if (rol == "Docente")
                        return RedirectToAction("Index", "Docente");

                    if (rol == "Alumno")
                        return RedirectToAction("Index", "Alumno");
                }
            }

            ModelState.AddModelError("", "Usuario o contraseña incorrectos");
            return View(model);
        }
    }
}