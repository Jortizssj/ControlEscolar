using ControlEscolar.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace ControlEscolar.Controllers
{
    public class AlumnoController : Controller
    {
        private readonly IConfiguration _configuration;

        public AlumnoController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private int ObtenerIdAlumno()
        {
            return Convert.ToInt32(HttpContext.Session.GetString("IdPersona"));
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult MisInscripciones()
        {
            int idAlumno = ObtenerIdAlumno();
            List<Inscripcion> lista = new List<Inscripcion>();

            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"
        SELECT g.nombre_grupo
        FROM Inscripciones i
        INNER JOIN Grupos g ON i.id_grupo_fk = g.id_grupo
        WHERE i.id_alumno_fk = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idAlumno);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Inscripcion
                    {
                        nombre_grupo = reader["nombre_grupo"].ToString()
                    });
                }
            }

            return View(lista);
        }

        public IActionResult MisCalificaciones()
        {
            int idAlumno = ObtenerIdAlumno();
            List<Calificacion> lista = new List<Calificacion>();

            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"
        SELECT g.nombre_grupo, c.calificacion
        FROM Calificaciones c
        INNER JOIN Grupos g ON c.id_grupo_fk = g.id_grupo
        WHERE c.id_alumno_fk = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idAlumno);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Calificacion
                    {
                        nombre_grupo = reader["nombre_grupo"].ToString(),
                        calificacion = Convert.ToDecimal(reader["calificacion"])
                    });
                }
            }

            return View(lista);
        }
    }
}
