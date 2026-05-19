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

            string connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn =
                new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT
                        u.id_usuario,
                        u.password,
                        u.id_persona_fk,
                        r.nombre_rol
                    FROM Usuarios u
                    INNER JOIN Roles r
                        ON u.id_rol_fk = r.id_rol
                    WHERE u.username = @username";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@username", model.Username);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string hashGuardado =
                        reader["password"].ToString();

                    bool passwordCorrecto =
                        BCrypt.Net.BCrypt.Verify(
                            model.Password,
                            hashGuardado
                        );

                    if (passwordCorrecto)
                    {
                        string rol =
                            reader["nombre_rol"].ToString();

                        HttpContext.Session.SetString(
                            "Rol",
                            rol
                        );

                        HttpContext.Session.SetString(
                            "IdPersona",
                            reader["id_persona_fk"].ToString()
                        );


                        if (rol == "Administrador")
                            return RedirectToAction(
                                "Index",
                                "Admin"
                            );

                        if (rol == "Docente")
                            return RedirectToAction(
                                "Index",
                                "Docente"
                            );

                        if (rol == "Alumno")
                            return RedirectToAction(
                                "Index",
                                "Alumno"
                            );
                    }
                }
            }

            ModelState.AddModelError(
                "",
                "Usuario o contraseña incorrectos"
            );

            return View(model);
        }
    }
}