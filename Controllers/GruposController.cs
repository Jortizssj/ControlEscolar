using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ControlEscolar.Models;

namespace ControlEscolar.Controllers
{
    public class GruposController : Controller
    {
        private readonly IConfiguration _configuration;

        public GruposController(IConfiguration configuration)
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

            var lista = new List<dynamic>();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"SELECT g.id_grupo, g.nombre_grupo,
                        m.nombre_materia,
                        d.nombre AS docente,
                        c.nombre_ciclo
                        FROM Grupos g
                        INNER JOIN Materias m ON g.id_materia_fk = m.id_materia
                        INNER JOIN Docentes d ON g.id_docente_fk = d.id_docente
                        INNER JOIN Ciclos_Escolares c ON g.id_ciclo_fk = c.id_ciclo";

                var cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new
                    {
                        id = reader["id_grupo"],
                        grupo = reader["nombre_grupo"],
                        materia = reader["nombre_materia"],
                        docente = reader["docente"],
                        ciclo = reader["nombre_ciclo"]
                    });
                }
            }

            return View(lista);
        }

        private void CargarCombos()
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                var materias = new List<dynamic>();
                var cmd1 = new MySqlCommand("SELECT * FROM Materias", conn);
                var r1 = cmd1.ExecuteReader();
                while (r1.Read())
                {
                    materias.Add(new { id = r1["id_materia"], nombre = r1["nombre_materia"] });
                }
                r1.Close();

                var docentes = new List<dynamic>();
                var cmd2 = new MySqlCommand("SELECT * FROM Docentes", conn);
                var r2 = cmd2.ExecuteReader();
                while (r2.Read())
                {
                    docentes.Add(new { id = r2["id_docente"], nombre = r2["nombre"] });
                }
                r2.Close();

                var ciclos = new List<dynamic>();
                var cmd3 = new MySqlCommand("SELECT * FROM Ciclos_Escolares", conn);
                var r3 = cmd3.ExecuteReader();
                while (r3.Read())
                {
                    ciclos.Add(new { id = r3["id_ciclo"], nombre = r3["nombre_ciclo"] });
                }

                ViewBag.Materias = materias;
                ViewBag.Docentes = docentes;
                ViewBag.Ciclos = ciclos;
            }
        }

        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Grupo grupo)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"INSERT INTO Grupos
                        (nombre_grupo, id_materia_fk, id_docente_fk, id_ciclo_fk)
                        VALUES (@nombre, @materia, @docente, @ciclo)";

                var cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nombre", grupo.nombre_grupo);
                cmd.Parameters.AddWithValue("@materia", grupo.id_materia_fk);
                cmd.Parameters.AddWithValue("@docente", grupo.id_docente_fk);
                cmd.Parameters.AddWithValue("@ciclo", grupo.id_ciclo_fk);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            Grupo grupo = new Grupo();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = "SELECT * FROM Grupos WHERE id_grupo = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    grupo.id_grupo = Convert.ToInt32(reader["id_grupo"]);
                    grupo.nombre_grupo = reader["nombre_grupo"].ToString();
                    grupo.id_materia_fk = Convert.ToInt32(reader["id_materia_fk"]);
                    grupo.id_docente_fk = Convert.ToInt32(reader["id_docente_fk"]);
                    grupo.id_ciclo_fk = Convert.ToInt32(reader["id_ciclo_fk"]);
                }
            }

            return View(grupo);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();
                var cmd = new MySqlCommand("DELETE FROM Grupos WHERE id_grupo=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            Grupo grupo = new Grupo();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = "SELECT * FROM Grupos WHERE id_grupo = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    grupo.id_grupo = Convert.ToInt32(reader["id_grupo"]);
                    grupo.nombre_grupo = reader["nombre_grupo"].ToString();
                    grupo.id_materia_fk = Convert.ToInt32(reader["id_materia_fk"]);
                    grupo.id_docente_fk = Convert.ToInt32(reader["id_docente_fk"]);
                    grupo.id_ciclo_fk = Convert.ToInt32(reader["id_ciclo_fk"]);
                }
            }
            CargarCombos();

            return View(grupo);
        }

        [HttpPost]
        public IActionResult Edit(Grupo grupo)
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"UPDATE Grupos SET
                        nombre_grupo = @nombre,
                        id_materia_fk = @materia,
                        id_docente_fk = @docente,
                        id_ciclo_fk = @ciclo
                        WHERE id_grupo = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", grupo.id_grupo);
                cmd.Parameters.AddWithValue("@nombre", grupo.nombre_grupo);
                cmd.Parameters.AddWithValue("@materia", grupo.id_materia_fk);
                cmd.Parameters.AddWithValue("@docente", grupo.id_docente_fk);
                cmd.Parameters.AddWithValue("@ciclo", grupo.id_ciclo_fk);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult BuscarAjax(string texto)
        {
            var lista = new List<object>();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"SELECT g.id_grupo, g.nombre_grupo,
                                m.nombre_materia,
                                d.nombre AS docente,
                                c.nombre_ciclo
                         FROM Grupos g
                         INNER JOIN Materias m ON g.id_materia_fk = m.id_materia
                         INNER JOIN Docentes d ON g.id_docente_fk = d.id_docente
                         INNER JOIN Ciclos_Escolares c ON g.id_ciclo_fk = c.id_ciclo
                         WHERE g.nombre_grupo LIKE @texto
                         OR m.nombre_materia LIKE @texto
                         OR d.nombre LIKE @texto
                         OR c.nombre_ciclo LIKE @texto";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new
                    {
                        id_grupo = Convert.ToInt32(reader["id_grupo"]),
                        nombre_grupo = reader["nombre_grupo"].ToString(),
                        nombre_materia = reader["nombre_materia"].ToString(),
                        docente = reader["docente"].ToString(),
                        nombre_ciclo = reader["nombre_ciclo"].ToString()
                    });
                }
            }

            return Json(lista);
        }
    }
}
