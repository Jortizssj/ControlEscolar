using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ControlEscolar.Models;

namespace ControlEscolar.Controllers
{
    public class AlumnosController : Controller
    {
        private readonly IConfiguration _configuration;

        public AlumnosController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private bool EsAdmin()
        {
            var rol = HttpContext.Session.GetString("Rol");
            return rol == "Administrador";
        }

        public IActionResult Index()
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            List<Alumno> lista = new List<Alumno>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Alumnos";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Alumno
                    {
                        id_alumno = Convert.ToInt32(reader["id_alumno"]),
                        nombre = reader["nombre"].ToString(),
                        apellido_paterno = reader["apellido_paterno"].ToString(),
                        apellido_materno = reader["apellido_materno"].ToString(),
                        email = reader["email"].ToString(),
                        direccion = reader["direccion"].ToString(),
                        telefono = reader["telefono"].ToString()
                    });
                }
            }

            return View(lista);
        }

        public IActionResult Create()
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Alumno alumno)
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(alumno);

            try
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection");

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO Alumnos 
                            (nombre, apellido_paterno, apellido_materno, fecha_nacimiento, email, direccion, telefono)
                            VALUES (@nombre, @ap, @am, @fecha, @email, @direccion, @telefono)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", alumno.nombre);
                    cmd.Parameters.AddWithValue("@ap", alumno.apellido_paterno);
                    cmd.Parameters.AddWithValue("@am", alumno.apellido_materno);
                    cmd.Parameters.AddWithValue("@fecha", alumno.fecha_nacimiento);
                    cmd.Parameters.AddWithValue("@email", alumno.email);
                    cmd.Parameters.AddWithValue("@direccion", alumno.direccion ?? "");
                    cmd.Parameters.AddWithValue("@telefono", alumno.telefono ?? "");

                    cmd.ExecuteNonQuery();
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error al guardar: " + ex.Message);
                return View(alumno);
            }
        }

        public IActionResult Delete(int id)
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            Alumno alumno = new Alumno();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Alumnos WHERE id_alumno = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    alumno.id_alumno = Convert.ToInt32(reader["id_alumno"]);
                    alumno.nombre = reader["nombre"].ToString();
                    alumno.apellido_paterno = reader["apellido_paterno"].ToString();
                    alumno.apellido_materno = reader["apellido_materno"].ToString();
                }
            }

            return View(alumno);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Alumnos WHERE id_alumno = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            Alumno alumno = new Alumno();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Alumnos WHERE id_alumno = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    alumno.id_alumno = Convert.ToInt32(reader["id_alumno"]);
                    alumno.nombre = reader["nombre"].ToString();
                    alumno.apellido_paterno = reader["apellido_paterno"].ToString();
                    alumno.apellido_materno = reader["apellido_materno"].ToString();

                    if (reader["fecha_nacimiento"] != DBNull.Value)
                    {
                        alumno.fecha_nacimiento = Convert.ToDateTime(reader["fecha_nacimiento"]);
                    }

                    alumno.email = reader["email"].ToString();
                    alumno.direccion = reader["direccion"].ToString();
                    alumno.telefono = reader["telefono"].ToString();
                }
                else
                {
                    // Si por alguna razón el alumno no existe, lo regresamos a la lista
                    return RedirectToAction("Index");
                }
            }

            return View(alumno);
        }

        [HttpPost]
        public IActionResult Edit(Alumno alumno)
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(alumno);

            try
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection");

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"UPDATE Alumnos SET
                            nombre = @nombre,
                            apellido_paterno = @ap,
                            apellido_materno = @am,
                            fecha_nacimiento = @fecha,
                            email = @email,
                            direccion = @direccion,
                            telefono = @telefono
                            WHERE id_alumno = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", alumno.id_alumno);
                    cmd.Parameters.AddWithValue("@nombre", alumno.nombre);
                    cmd.Parameters.AddWithValue("@ap", alumno.apellido_paterno);
                    cmd.Parameters.AddWithValue("@am", alumno.apellido_materno);
                    cmd.Parameters.AddWithValue("@fecha", alumno.fecha_nacimiento);
                    cmd.Parameters.AddWithValue("@email", alumno.email);
                    cmd.Parameters.AddWithValue("@direccion", alumno.direccion ?? "");
                    cmd.Parameters.AddWithValue("@telefono", alumno.telefono ?? "");

                    cmd.ExecuteNonQuery();
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ocurrió un error al actualizar: " + ex.Message);
                return View(alumno);
            }
        }

        [HttpPost]
        public JsonResult DeleteAjax([FromBody] DeleteRequest req)
        {
            try
            {
                int id = req.id;

                string cs = _configuration.GetConnectionString("DefaultConnection");

                using (MySqlConnection conn = new MySqlConnection(cs))
                {
                    conn.Open();

                    string query = "DELETE FROM Alumnos WHERE id_alumno = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    int filas = cmd.ExecuteNonQuery();

                    return Json(new { success = filas > 0 });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult BuscarAjax(string texto)
        {
            List<Alumno> lista = new List<Alumno>();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"SELECT * FROM Alumnos
                         WHERE nombre LIKE @texto
                         OR apellido_paterno LIKE @texto
                         OR email LIKE @texto";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Alumno
                    {
                        id_alumno = Convert.ToInt32(reader["id_alumno"]),
                        nombre = reader["nombre"].ToString(),
                        apellido_paterno = reader["apellido_paterno"].ToString(),
                        email = reader["email"] == DBNull.Value ? "" : reader["email"].ToString()
                    });
                }
            }

            return Json(lista);
        }
    }
}
