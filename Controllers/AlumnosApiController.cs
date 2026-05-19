using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using ControlEscolar.Models;

namespace ControlEscolar.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlumnosApiController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AlumnosApiController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================
        // GET: api/alumnosapi
        // =========================================
        [HttpGet]
        public IActionResult GetAlumnos()
        {
            List<Alumno> lista = new List<Alumno>();

            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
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
                        fecha_nacimiento = Convert.ToDateTime(reader["fecha_nacimiento"]),
                        email = reader["email"].ToString()
                    });
                }
            }

            return Ok(lista);
        }

        // =========================================
        // GET BY ID
        // =========================================
        [HttpGet("{id}")]
        public IActionResult GetAlumno(int id)
        {
            Alumno alumno = null;

            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = "SELECT * FROM Alumnos WHERE id_alumno = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", id);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    alumno = new Alumno
                    {
                        id_alumno = Convert.ToInt32(reader["id_alumno"]),
                        nombre = reader["nombre"].ToString(),
                        apellido_paterno = reader["apellido_paterno"].ToString(),
                        apellido_materno = reader["apellido_materno"].ToString(),
                        fecha_nacimiento = Convert.ToDateTime(reader["fecha_nacimiento"]),
                        email = reader["email"].ToString()
                    };
                }
            }

            if (alumno == null)
                return NotFound();

            return Ok(alumno);
        }

        // =========================================
        // POST
        // =========================================
        [HttpPost]
        public IActionResult CreateAlumno([FromBody] Alumno alumno)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"INSERT INTO Alumnos
                (nombre, apellido_paterno, apellido_materno, fecha_nacimiento, email)
                VALUES
                (@nombre, @ap, @am, @fecha, @email)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nombre", alumno.nombre);
                cmd.Parameters.AddWithValue("@ap", alumno.apellido_paterno);
                cmd.Parameters.AddWithValue("@am", alumno.apellido_materno);
                cmd.Parameters.AddWithValue("@fecha", alumno.fecha_nacimiento);
                cmd.Parameters.AddWithValue("@email", alumno.email);

                cmd.ExecuteNonQuery();
            }

            return Ok(new
            {
                mensaje = "Alumno agregado correctamente"
            });
        }

        // =========================================
        // PUT
        // =========================================
        [HttpPut("{id}")]
        public IActionResult EditAlumno(int id, [FromBody] Alumno alumno)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = @"UPDATE Alumnos
                                 SET nombre = @nombre,
                                     apellido_paterno = @ap,
                                     apellido_materno = @am,
                                     fecha_nacimiento = @fecha,
                                     email = @email
                                 WHERE id_alumno = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@nombre", alumno.nombre);
                cmd.Parameters.AddWithValue("@ap", alumno.apellido_paterno);
                cmd.Parameters.AddWithValue("@am", alumno.apellido_materno);
                cmd.Parameters.AddWithValue("@fecha", alumno.fecha_nacimiento);
                cmd.Parameters.AddWithValue("@email", alumno.email);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            return Ok(new
            {
                mensaje = "Alumno actualizado"
            });
        }

        // =========================================
        // DELETE
        // =========================================
        [HttpDelete("{id}")]
        public IActionResult DeleteAlumno(int id)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();

                string query = "DELETE FROM Alumnos WHERE id_alumno = @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }

            return Ok(new
            {
                mensaje = "Alumno eliminado"
            });
        }
    }
}

