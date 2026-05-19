using ControlEscolar.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ControlEscolar.Controllers
{
    public class MateriasController : Controller
    {
        private readonly IConfiguration _configuration;

        public MateriasController(IConfiguration configuration)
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

            List<Materia> lista = new List<Materia>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Materias";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Materia
                    {
                        id_materia = Convert.ToInt32(reader["id_materia"]),
                        nombre_materia = reader["nombre_materia"].ToString(),
                        creditos = Convert.ToInt32(reader["creditos"])
                    });
                }
            }

            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Materia materia)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Materias(nombre_materia, creditos) VALUES(@nombre, @creditos)";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nombre", materia.nombre_materia);
                cmd.Parameters.AddWithValue("@creditos", materia.creditos);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Materia materia = new Materia();

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Materias WHERE id_materia=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    materia.id_materia = Convert.ToInt32(reader["id_materia"]);
                    materia.nombre_materia = reader["nombre_materia"].ToString();
                    materia.creditos = Convert.ToInt32(reader["creditos"]);
                }
            }

            return View(materia);
        }

        [HttpPost]
        public IActionResult Edit(Materia materia)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = @"UPDATE Materias 
                        SET nombre_materia=@nombre, creditos=@creditos
                        WHERE id_materia=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", materia.id_materia);
                cmd.Parameters.AddWithValue("@nombre", materia.nombre_materia);
                cmd.Parameters.AddWithValue("@creditos", materia.creditos);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            Materia materia = new Materia();

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Materias WHERE id_materia=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    materia.id_materia = Convert.ToInt32(reader["id_materia"]);
                    materia.nombre_materia = reader["nombre_materia"].ToString();
                }
            }

            return View(materia);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Materias WHERE id_materia=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult BuscarAjax(string texto)
        {
            List<Materia> lista = new List<Materia>();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"SELECT * FROM Materias
                         WHERE nombre_materia LIKE @texto
                         OR creditos LIKE @texto";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Materia
                    {
                        id_materia = Convert.ToInt32(reader["id_materia"]),
                        nombre_materia = reader["nombre_materia"].ToString(),
                        creditos = Convert.ToInt32(reader["creditos"])
                    });
                }
            }

            return Json(lista);
        }
    }
}
