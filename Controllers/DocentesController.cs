using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ControlEscolar.Models;

namespace ControlEscolar.Controllers
{
    public class DocentesController : Controller
    {
        private readonly IConfiguration _configuration;

        public DocentesController(IConfiguration configuration)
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

            List<Docente> lista = new List<Docente>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Docentes";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Docente
                    {
                        id_docente = Convert.ToInt32(reader["id_docente"]),
                        nombre = reader["nombre"].ToString(),
                        apellido_paterno = reader["apellido_paterno"].ToString(),
                        apellido_materno = reader["apellido_materno"].ToString(),
                        email = reader["email"].ToString(),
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
        public IActionResult Create(Docente docente)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"INSERT INTO Docentes
                        (nombre, apellido_paterno, apellido_materno, email, telefono)
                        VALUES (@nombre, @ap, @am, @email, @telefono)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nombre", docente.nombre);
                cmd.Parameters.AddWithValue("@ap", docente.apellido_paterno);
                cmd.Parameters.AddWithValue("@am", docente.apellido_materno);
                cmd.Parameters.AddWithValue("@email", docente.email);
                cmd.Parameters.AddWithValue("@telefono", docente.telefono);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Docente docente = new Docente();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Docentes WHERE id_docente = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    docente.id_docente = Convert.ToInt32(reader["id_docente"]);
                    docente.nombre = reader["nombre"].ToString();
                    docente.apellido_paterno = reader["apellido_paterno"].ToString();
                    docente.apellido_materno = reader["apellido_materno"].ToString();
                    docente.email = reader["email"].ToString();
                    docente.telefono = reader["telefono"].ToString();
                }
            }

            return View(docente);
        }

        [HttpPost]
        public IActionResult Edit(Docente docente)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"UPDATE Docentes SET
                        nombre=@nombre,
                        apellido_paterno=@ap,
                        apellido_materno=@am,
                        email=@email,
                        telefono=@telefono
                        WHERE id_docente=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", docente.id_docente);
                cmd.Parameters.AddWithValue("@nombre", docente.nombre);
                cmd.Parameters.AddWithValue("@ap", docente.apellido_paterno);
                cmd.Parameters.AddWithValue("@am", docente.apellido_materno);
                cmd.Parameters.AddWithValue("@email", docente.email);
                cmd.Parameters.AddWithValue("@telefono", docente.telefono);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            Docente docente = new Docente();

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Docentes WHERE id_docente=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    docente.id_docente = Convert.ToInt32(reader["id_docente"]);
                    docente.nombre = reader["nombre"].ToString();
                }
            }

            return View(docente);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Docentes WHERE id_docente=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult BuscarAjax(string texto)
        {
            List<Docente> lista = new List<Docente>();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"SELECT * FROM Docentes
                         WHERE nombre LIKE @texto
                         OR apellido_paterno LIKE @texto
                         OR email LIKE @texto";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Docente
                    {
                        id_docente = Convert.ToInt32(reader["id_docente"]),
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
