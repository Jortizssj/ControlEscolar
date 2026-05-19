using ControlEscolar.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ControlEscolar.Controllers
{
    public class InscripcionesController : Controller
    {
        private readonly IConfiguration _configuration;

        public InscripcionesController(IConfiguration configuration)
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

            List<Inscripcion> lista = new List<Inscripcion>();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"
               SELECT i.id_inscripcion,
               CONCAT(a.nombre, ' ', a.apellido_paterno) AS alumno,
               g.nombre_grupo AS grupo,
               i.fecha_inscripcion
               FROM Inscripciones i
               INNER JOIN Alumnos a ON i.id_alumno_fk = a.id_alumno
               INNER JOIN Grupos g ON i.id_grupo_fk = g.id_grupo";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Inscripcion
                    {
                        id_inscripcion = Convert.ToInt32(reader["id_inscripcion"]),
                        nombre_alumno = reader["alumno"].ToString(),
                        nombre_grupo = reader["grupo"].ToString(),
                        fecha_inscripcion = Convert.ToDateTime(reader["fecha_inscripcion"])
                    });
                }
            }

            return View(lista);
        }

        public IActionResult Create()
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            CargarCombos();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Inscripcion ins)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string checkQuery = @"SELECT COUNT(*) 
                              FROM Inscripciones 
                              WHERE id_alumno_fk = @alumno 
                              AND id_grupo_fk = @grupo";

                MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@alumno", ins.id_alumno_fk);
                checkCmd.Parameters.AddWithValue("@grupo", ins.id_grupo_fk);

                int existe = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existe > 0)
                {
                    ViewBag.Error = "El alumno ya está inscrito en este grupo.";
                    CargarCombos();
                    return View(ins);
                }

                string query = @"INSERT INTO Inscripciones 
                        (id_alumno_fk, id_grupo_fk, fecha_inscripcion)
                        VALUES (@alumno, @grupo, @fecha)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@alumno", ins.id_alumno_fk);
                cmd.Parameters.AddWithValue("@grupo", ins.id_grupo_fk);
                cmd.Parameters.AddWithValue("@fecha", DateTime.Now);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        private void CargarCombos()
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                var alumnos = new List<dynamic>();
                var cmdA = new MySqlCommand("SELECT id_alumno, nombre FROM Alumnos", conn);
                var rA = cmdA.ExecuteReader();

                while (rA.Read())
                {
                    alumnos.Add(new
                    {
                        id = rA["id_alumno"],
                        nombre = rA["nombre"].ToString()
                    });
                }
                rA.Close();

                var grupos = new List<dynamic>();
                var cmdG = new MySqlCommand("SELECT id_grupo, nombre_grupo FROM Grupos", conn);
                var rG = cmdG.ExecuteReader();

                while (rG.Read())
                {
                    grupos.Add(new
                    {
                        id = rG["id_grupo"],
                        nombre = rG["nombre_grupo"].ToString()
                    });
                }

                ViewBag.Alumnos = alumnos;
                ViewBag.Grupos = grupos;
            }
        }

        public IActionResult Delete(int id)
        {
            if (!EsAdmin())
                return RedirectToAction("Login", "Account");

            Inscripcion ins = new Inscripcion();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"
        SELECT i.id_inscripcion,
               CONCAT(a.nombre, ' ', a.apellido_paterno) AS alumno,
               g.nombre_grupo AS grupo
        FROM Inscripciones i
        INNER JOIN Alumnos a ON i.id_alumno_fk = a.id_alumno
        INNER JOIN Grupos g ON i.id_grupo_fk = g.id_grupo
        WHERE i.id_inscripcion = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    ins.id_inscripcion = Convert.ToInt32(reader["id_inscripcion"]);
                    ins.nombre_alumno = reader["alumno"].ToString();
                    ins.nombre_grupo = reader["grupo"].ToString();
                }
            }

            return View(ins);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = "DELETE FROM Inscripciones WHERE id_inscripcion = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult BuscarAjax(string texto)
        {
            List<Inscripcion> lista = new List<Inscripcion>();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"SELECT i.id_inscripcion,
                                CONCAT(a.nombre, ' ', a.apellido_paterno) AS alumno,
                                g.nombre_grupo AS grupo,
                                i.fecha_inscripcion
                         FROM Inscripciones i
                         INNER JOIN Alumnos a ON i.id_alumno_fk = a.id_alumno
                         INNER JOIN Grupos g ON i.id_grupo_fk = g.id_grupo
                         WHERE a.nombre LIKE @texto
                         OR a.apellido_paterno LIKE @texto
                         OR g.nombre_grupo LIKE @texto";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Inscripcion
                    {
                        id_inscripcion = Convert.ToInt32(reader["id_inscripcion"]),
                        nombre_alumno = reader["alumno"].ToString(),
                        nombre_grupo = reader["grupo"].ToString(),
                        fecha_inscripcion = Convert.ToDateTime(reader["fecha_inscripcion"])
                    });
                }
            }

            return Json(lista);
        }
    }
}
