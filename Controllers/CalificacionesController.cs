using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ControlEscolar.Models;

namespace ControlEscolar.Controllers
{
    public class CalificacionesController : Controller
    {
        private readonly IConfiguration _configuration;

        public CalificacionesController(IConfiguration configuration)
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

            List<Calificacion> lista = new List<Calificacion>();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"
        SELECT c.id_calificacion,
               CONCAT(a.nombre, ' ', a.apellido_paterno) AS alumno,
               g.nombre_grupo AS grupo,
               c.calificacion,
               c.fecha_registro
        FROM Calificaciones c
        INNER JOIN Alumnos a ON c.id_alumno_fk = a.id_alumno
        INNER JOIN Grupos g ON c.id_grupo_fk = g.id_grupo";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Calificacion
                    {
                        id_calificacion = Convert.ToInt32(reader["id_calificacion"]),
                        nombre_alumno = reader["alumno"].ToString(),
                        nombre_grupo = reader["grupo"].ToString(),
                        calificacion = Convert.ToDecimal(reader["calificacion"]),
                        fecha_registro = Convert.ToDateTime(reader["fecha_registro"])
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
        public IActionResult Create(Calificacion cal)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                // VALIDAR DUPLICADO
                string check = @"SELECT COUNT(*) FROM Calificaciones
                         WHERE id_alumno_fk = @alumno 
                         AND id_grupo_fk = @grupo";

                MySqlCommand cmdCheck = new MySqlCommand(check, conn);
                cmdCheck.Parameters.AddWithValue("@alumno", cal.id_alumno_fk);
                cmdCheck.Parameters.AddWithValue("@grupo", cal.id_grupo_fk);

                int existe = Convert.ToInt32(cmdCheck.ExecuteScalar());

                if (existe > 0)
                {
                    ViewBag.Error = "Ya existe calificación para este alumno en este grupo.";
                    CargarCombos();
                    return View(cal);
                }

                string query = @"INSERT INTO Calificaciones 
                        (id_alumno_fk, id_grupo_fk, calificacion)
                        VALUES (@alumno, @grupo, @calificacion)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@alumno", cal.id_alumno_fk);
                cmd.Parameters.AddWithValue("@grupo", cal.id_grupo_fk);
                cmd.Parameters.AddWithValue("@calificacion", cal.calificacion);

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
        [HttpGet]
        public JsonResult BuscarAjax(string texto)
        {
            var lista = new List<object>();
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();
                string query = @"SELECT 
                            a.nombre AS nombre_alumno,
                            g.nombre_grupo,
                            c.calificacion,
                            c.fecha_registro
                         FROM Calificaciones c
                         INNER JOIN Alumnos a ON c.id_alumno_fk = a.id_alumno
                         INNER JOIN Grupos g ON c.id_grupo_fk = g.id_grupo
                         WHERE a.nombre LIKE @texto
                         OR g.nombre_grupo LIKE @texto";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@texto", "%" + texto + "%");

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new
                    {
                        nombre_alumno = reader["nombre_alumno"].ToString(),
                        nombre_grupo = reader["nombre_grupo"].ToString(),
                        calificacion = reader["calificacion"] != DBNull.Value ? Convert.ToDecimal(reader["calificacion"]) : 0,
                        fecha_registro = reader["fecha_registro"] != DBNull.Value ? Convert.ToDateTime(reader["fecha_registro"]).ToString("yyyy-MM-ddT00:00:00") : null
                    });
                }
            }

            return Json(lista);
        }
    }
}
